using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace MetaDataStringEditor {
    class MetadataFile : IDisposable {
        public BinaryReader reader;

        private uint string_literal_offset;
        private uint string_literal_count;
        private long data_info_position;
        private uint string_literal_data_offset;
        private uint string_literal_data_count;
        private List<string_literal> string_literals = new List<string_literal>();
        public List<byte[]> str_bytes = new List<byte[]>();

        public MetadataFile(string full_name) {
            reader = new BinaryReader(File.OpenRead(full_name));

            read_header();

            read_literal();
            read_str_byte();

            Logger.info("base read complete");
        }

        private void read_header() {
            Logger.info("reading header");
            uint vansity = reader.ReadUInt32();
            if (vansity != 0xFAB11BAF) {
                throw new Exception("invalid file signature");
            }
            int version = reader.ReadInt32();
            string_literal_offset = reader.ReadUInt32();
            string_literal_count = reader.ReadUInt32();
            data_info_position = reader.BaseStream.Position;
            string_literal_data_offset = reader.ReadUInt32();
            string_literal_data_count = reader.ReadUInt32();
        }

        private void read_literal() {
            Logger.info("reading literals");
            ProgressBar.set_max((int)string_literal_count / 8);

            reader.BaseStream.Position = string_literal_offset;
            for (int i = 0; i < string_literal_count / 8; i++) {
                string_literals.Add(new string_literal {
                    length = reader.ReadUInt32(),
                    offset = reader.ReadUInt32()
                });
                ProgressBar.report();
            }
        }

        private void read_str_byte() {
            Logger.info("reading string bytes");
            ProgressBar.set_max(string_literals.Count);

            for (int i = 0; i < string_literals.Count; i++) {
                reader.BaseStream.Position = string_literal_data_offset + string_literals[i].offset;
                str_bytes.Add(reader.ReadBytes((int)string_literals[i].length));
                ProgressBar.report();
            }
        }

        public void write_to_new_file(string file_name) {
            BinaryWriter writer = new BinaryWriter(File.Create(file_name));

            reader.BaseStream.Position = 0;
            reader.BaseStream.CopyTo(writer.BaseStream);

            Logger.info("updating literals");
            ProgressBar.set_max(string_literals.Count);
            writer.BaseStream.Position = string_literal_offset;
            uint count = 0;
            for (int i = 0; i < string_literals.Count; i++) {

                string_literals[i].offset = count;
                string_literals[i].length = (uint)str_bytes[i].Length;

                writer.Write(string_literals[i].length);
                writer.Write(string_literals[i].offset);
                count += string_literals[i].length;

                ProgressBar.report();
            }

            var tmp = (string_literal_data_offset + count) % 4;
            if (tmp != 0) count += 4 - tmp;

            if (count > string_literal_data_count) {
                if (string_literal_data_offset + string_literal_data_count < writer.BaseStream.Length) {
                    string_literal_data_offset = (uint)writer.BaseStream.Length;
                }
            }
            string_literal_data_count = count;

            Logger.info("updating strings");
            ProgressBar.set_max(str_bytes.Count);
            writer.BaseStream.Position = string_literal_data_offset;
            for (int i = 0; i < str_bytes.Count; i++) {
                writer.Write(str_bytes[i]);
                ProgressBar.report();
            }

            Logger.info("updating header");
            writer.BaseStream.Position = data_info_position;
            writer.Write(string_literal_data_offset);
            writer.Write(string_literal_data_count);

            Logger.info("update complete");
            writer.Close();
        }

        public void Dispose() {
            reader?.Dispose();
        }

        public class string_literal {
            public uint length;
            public uint offset;
        }
    }
}
