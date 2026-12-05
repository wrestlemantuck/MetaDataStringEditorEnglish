using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MetaDataStringEditor {
    public partial class EditForm : Form {
        public EditForm() {
            InitializeComponent();
        }

        private EditorListItem item;

        public void ShowDialog(IWin32Window owner, EditorListItem item) {
            this.item = item;
            if (item.new_str_bytes != null) {
                text_box.Text = Encoding.UTF8.GetString(item.new_str_bytes);
            } else {
                text_box.Text = Encoding.UTF8.GetString(item.origin_str_bytes);
            }
            ShowDialog(owner);
        }

        private void save_button_click(object sender, EventArgs e) {
            Owner.Invoke(new Action(delegate {
                item.set_new_str(text_box.Text.Replace("\r", ""));
            }));
            Close();
        }

        private void discard_button_click(object sender, EventArgs e) {
            Close();
        }

        private void revert_button_click(object sender, EventArgs e) {
            Owner.Invoke(new Action(delegate {
                item.discard();
            }));
            Close();
        }
    }
}
