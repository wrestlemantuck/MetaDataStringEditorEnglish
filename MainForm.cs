using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace MetaDataStringEditor {
    public partial class MainForm : Form {
        public MainForm() {
            InitializeComponent();

            Logger.log_action += delegate (string msg) {
                if (InvokeRequired) {
                    Invoke(new Action(delegate { status_label.Text = msg; }));
                } else {
                    status_label.Text = msg;
                }
            };

            ProgressBar.set_max_action += delegate (int max) {
                if (InvokeRequired) {
                    Invoke(new Action(delegate {
                        progress_bar_item.Maximum = max;
                        progress_bar_item.Value = 0;
                    }));
                } else {
                    progress_bar_item.Maximum = max;
                    progress_bar_item.Value = 0;
                }
            };

            ProgressBar.plus_one_action += delegate {
                if (InvokeRequired) {
                    Invoke(new Action(delegate { progress_bar_item.Value++; }));
                } else {
                    progress_bar_item.Value++;
                }
            };

            ProgressBar.report_action += delegate (int val) {
                if (InvokeRequired) {
                    Invoke(new Action(delegate { progress_bar_item.Value = val; }));
                } else {
                    progress_bar_item.Value = val;
                }
            };
        }

        private form_status status = form_status.waiting;
        private MetadataFile file;
        private EditForm edit_form = new EditForm();

        private void load_menu_item_click(object sender, EventArgs e) {
            if (status == form_status.loading || status == form_status.saving) {
                Logger.error("background operation in progress");
                return;
            }

            if (open_file_dialog.ShowDialog(this) == DialogResult.OK) {
                status = form_status.loading;
                clear_form();
                ThreadPool.QueueUserWorkItem(delegate {
                    try {
                        file = new MetadataFile(open_file_dialog.FileName);
                        Invoke(new Action(delegate { Text = open_file_dialog.FileName; }));
                        Invoke(new Action(refresh_list_view));
                        status = form_status.editing;
                        Logger.info("load complete");
                    } catch (Exception ex) {
                        Logger.error(ex.ToString());
                        file?.Dispose();
                        file = null;
                        status = form_status.waiting;
                    }
                });
            }
        }

        private void refresh_list_view() {
            Logger.info("refreshing list");

            list_view.BeginUpdate();
            for (int i = 0; i < file.str_bytes.Count; i++) {
                EditorListItem item = new EditorListItem(file.str_bytes[i]) {
                    Tag = i
                };
                list_view.Items.Add(item);
            }
            list_view.EndUpdate();
        }

        private void save_as_menu_item_click(object sender, EventArgs e) {
            if (status != form_status.editing) {
                Logger.error("invalid state");
                return;
            }

            if (save_file_dialog.ShowDialog(this) == DialogResult.OK) {
                status = form_status.saving;

                ThreadPool.QueueUserWorkItem(delegate {
                    file.write_to_new_file(save_file_dialog.FileName);
                    status = form_status.editing;
                });
            }
        }

        private void close_file_menu_item_click(object sender, EventArgs e) {
            clear_form();
            status = form_status.waiting;
        }

        private void next_button_click(object sender, EventArgs e) {
            if (text_box.Text.Length > 0)
                search_to_next();
        }

        private void text_box_key_press(object sender, KeyPressEventArgs e) {
            if (e.KeyChar == '\r' && text_box.Text.Length > 0)
                search_to_next();
        }

        private void search_to_next() {
            string key_word = text_box.Text;
            int start = list_view.SelectedIndices.Count > 0 ? list_view.SelectedIndices[0] : -1;
            for (int i = 0; i < list_view.Items.Count; i++) {
                var item = list_view.Items[(i + start + 1) % list_view.Items.Count] as EditorListItem;
                if (item.match_key_word(key_word)) {
                    item.Selected = true;
                    item.EnsureVisible();
                    return;
                }

            }
            Logger.info("search string not found");
        }

        private void list_view_mouse_click(object sender, MouseEventArgs e)
        {
            var item = list_view.GetItemAt(e.X, e.Y);
            if (item != null)
            {
                item.Selected = true;
                context_menu.Show(list_view, e.Location);
            }
        }

        private void list_view_mouse_double_click(object sender, MouseEventArgs e) {
            var item = list_view.SelectedItems[0] as EditorListItem;
            start_editor(item);
        }

        private void edit_menu_item_click(object sender, EventArgs e)
        {
            var item = list_view.SelectedItems[0] as EditorListItem;
            start_editor(item);
        }

        private void start_editor(EditorListItem item)
        {
            edit_form.ShowDialog(this, item);
            if (item.is_edit)
                file.str_bytes[(int)item.Tag] = item.new_str_bytes;
            else
                file.str_bytes[(int)item.Tag] = item.origin_str_bytes;
        }

        private void clear_form() {
            list_view.Items.Clear();
            file?.Dispose();
            file = null;
            Text = "MetadataStringEditor";
        }

        private enum form_status { waiting, loading, saving, editing }

    }

    public static class Logger {
        public static Action<string> log_action;

        private static void write(string level, string msg) {
            log_action($"[{level}] {msg}");
        }

        public static void debug(string msg) { write("debug", msg); }
        public static void info(string msg) { write("info", msg); }
        public static void error(string msg) { write("error", msg); }
    }

    public static class ProgressBar {
        public static Action<int> set_max_action;
        public static Action plus_one_action;
        public static Action<int> report_action;

        public static void set_max(int max) => set_max_action(max);
        public static void report(int val) => report_action(val);
        public static void report() => plus_one_action();
    }

}
