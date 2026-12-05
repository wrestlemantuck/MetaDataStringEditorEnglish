using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetaDataStringEditor {

    public class EditorListItem : ListViewItem {

        public bool is_edit { private set; get; }
        public byte[] origin_str_bytes { private set; get; }
        public byte[] new_str_bytes { private set; get; }

        public EditorListItem(byte[] origin_str_bytes) {
            this.origin_str_bytes = origin_str_bytes;
            is_edit = false;

            Text = Encoding.UTF8.GetString(origin_str_bytes);
            SubItems.Add("");
            SubItems.Add("");
        }

        public void set_new_str(string new_string) {
            new_str_bytes = Encoding.UTF8.GetBytes(new_string);
            is_edit = !Equals(origin_str_bytes, new_str_bytes);

            SubItems[1].Text = is_edit ? new_string : "";
            SubItems[2].Text = is_edit ? "*" : "";
        }

        public void discard() {
            new_str_bytes = null;
            is_edit = false;

            SubItems[1].Text = "";
            SubItems[2].Text = "";
        }

        public bool match_key_word(string key_word) {
            return Text.ToLower().Contains(key_word.ToLower()) ||
                SubItems[0].Text.ToLower().Contains(key_word.ToLower()) ||
                SubItems[1].Text.ToLower().Contains(key_word.ToLower());
        }
    }
}
