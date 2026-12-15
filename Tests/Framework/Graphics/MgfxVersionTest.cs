// MonoGame - Copyright (C) MonoGame Foundation, Inc
// This file is subject to the terms and conditions defined in
// file 'LICENSE.txt', which is part of this source code package.

using System;
using System.IO;
using Microsoft.Xna.Framework.Graphics;
using NUnit.Framework;

namespace MonoGame.Tests.Graphics
{
    // The MGFX header's version byte decides which layout the reader expects.
    // Upstream owns 12 to 99; this fork's revisions start at 100.
    [NonParallelizable]
    [RunOnUiTestFixture]
    class MgfxVersionTest : GraphicsDeviceTestFixtureBase
    {
        private const int VersionOffset = 4; // after the "MGFX" signature

        private static byte[] StockEffectWithVersion(int version)
        {
            var code = (byte[])EffectResource.BasicEffect.Bytecode.Clone();
            code[VersionOffset] = (byte)version;
            return code;
        }

        // The version byte of the first MGFX header in a file: a .mgfxo starts with one,
        // and an .xnb carries one after its type-reader list.
        private static int MgfxVersion(byte[] file)
        {
            for (var i = 0; i + VersionOffset < file.Length; i++)
            {
                if (file[i] == 'M' && file[i + 1] == 'G' && file[i + 2] == 'F' && file[i + 3] == 'X')
                    return file[i + VersionOffset];
            }
            throw new InvalidDataException("The file has no MGFX header.");
        }

        [Test]
        public void StockEffectLoads()
        {
            // Phase 1 regenerated every built-in effect, checked in or generated, as v100.
            Assert.That(EffectResource.BasicEffect.Bytecode[VersionOffset], Is.EqualTo(100));
            Assert.DoesNotThrow(() => new Effect(gd, EffectResource.BasicEffect.Bytecode).Dispose());
        }

        [Test]
        public void LegacyEffectsLoad()
        {
            // Frozen v10 and v11 effects for this platform, built before the fork moved to v100.
            var files = Directory.GetFiles(Paths.LegacyEffect());
            Assert.That(files, Is.Not.Empty);

            foreach (var file in files)
            {
                var bytes = File.ReadAllBytes(file);
                Assert.That(MgfxVersion(bytes), Is.EqualTo(10).Or.EqualTo(11), file);

                if (Path.GetExtension(file) == ".xnb")
                {
                    var effect = content.Load<Effect>(Path.ChangeExtension(file, null));
                    Assert.That(effect.CurrentTechnique.Passes, Is.Not.Empty, file);
                    effect.CurrentTechnique.Passes[0].Apply();
                }
                else
                {
                    using var effect = new Effect(gd, bytes);
                    Assert.That(effect.CurrentTechnique.Passes, Is.Not.Empty, file);
                    effect.CurrentTechnique.Passes[0].Apply();
                }
            }
        }

        [TestCase(12)]
        [TestCase(13)]
        [TestCase(50)]
        [TestCase(99)]
        [TestCase(101)]
        [TestCase(255)]
        public void RejectsVersionsItCannotParse(int version)
        {
            var ex = Assert.Throws<Exception>(() => new Effect(gd, StockEffectWithVersion(version)));
            Assert.That(ex.Message, Does.Contain("newer release"));
        }

        [TestCase(0)]
        [TestCase(9)]
        public void RejectsVersionsOlderThanTen(int version)
        {
            var ex = Assert.Throws<Exception>(() => new Effect(gd, StockEffectWithVersion(version)));
            Assert.That(ex.Message, Does.Contain("older release"));
        }
    }
}
