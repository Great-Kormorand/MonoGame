using System.IO;

namespace MonoGame.Effect
{
    internal partial class ShaderData
    {
        public void Write(BinaryWriter writer, Options options)
        {
            // The stage as a ShaderStage value. Before version 100 this byte was a
            // vertex-shader flag (1 = vertex), so its meaning depends on the version.
            writer.Write((byte)Stage);

            writer.Write(SourceFile ?? "<unknown>");
            writer.Write(Entrypoint ?? "<unknown>");

            writer.Write(ShaderCode.Length);
            writer.Write(ShaderCode);

            writer.Write(checked((ushort)_samplers.Length));
            foreach (var sampler in _samplers)
            {
                writer.Write((byte)sampler.type);
                writer.Write((byte)sampler.textureSlot);
                writer.Write((byte)sampler.samplerSlot);

				if (sampler.state != null)
				{
					writer.Write(true);
					writer.Write((byte)sampler.state.AddressU);
					writer.Write((byte)sampler.state.AddressV);
					writer.Write((byte)sampler.state.AddressW);
                    writer.Write(sampler.state.BorderColor.R);
                    writer.Write(sampler.state.BorderColor.G);
                    writer.Write(sampler.state.BorderColor.B);
                    writer.Write(sampler.state.BorderColor.A);
					writer.Write((byte)sampler.state.Filter);
					writer.Write(sampler.state.MaxAnisotropy);
					writer.Write(sampler.state.MaxMipLevel);
					writer.Write(sampler.state.MipMapLevelOfDetailBias);
				}
				else
					writer.Write(false);

                writer.Write(sampler.samplerName);

                writer.Write(checked((ushort)sampler.parameter));
            }

            writer.Write(checked((ushort)_cbuffers.Length));
            foreach (var cb in _cbuffers)
                writer.Write(checked((ushort)cb));

            writer.Write(checked((ushort)_attributes.Length));
            foreach (var attrib in _attributes)
            {
                writer.Write(attrib.name);
                writer.Write((byte)attrib.usage);
                writer.Write((byte)attrib.index);
                writer.Write((short)attrib.location);
            }
        }
    }
}