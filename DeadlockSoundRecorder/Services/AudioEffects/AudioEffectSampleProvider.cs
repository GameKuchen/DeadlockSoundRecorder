
using NAudio.Wave;
using System;
using System.Collections.Generic;

namespace DeadlockSoundRecorder.Services.AudioEffects
{
    public class AudioEffectSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider _source;
        private readonly AudioEffect[][] _effectChains;
        private readonly int _channels;

        public WaveFormat WaveFormat => _source.WaveFormat;

        public AudioEffectSampleProvider(
            ISampleProvider source,
            AudioEffect[][] effectChains)
        {
            _source = source;
            _effectChains = effectChains;
            _channels = source.WaveFormat.Channels;

            if (_effectChains.Length != _channels)
                throw new ArgumentException(
                    "There must be one effect chain per audio channel.");
        }

        public int Read(float[] buffer, int offset, int count)
        {
            int samplesRead = _source.Read(buffer, offset, count);

            for (int i = 0; i < samplesRead; i++)
            {
                int channel = i % _channels;

                float sample = buffer[offset + i];

                foreach (var effect in _effectChains[channel])
                {
                    sample = effect.Process(sample);
                }

                buffer[offset + i] = sample;
            }

            return samplesRead;
        }

        public void ResetEffects()
        {
            foreach (var chain in _effectChains)
            {
                foreach (var effect in chain)
                {
                    effect.Reset();
                }
            }
        }
    }
}
