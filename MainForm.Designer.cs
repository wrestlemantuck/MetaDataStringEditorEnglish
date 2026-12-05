namespace MetaDataStringEditor {
    partial class MainForm {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menu_strip = new System.Windows.Forms.MenuStrip();
            this.load_menu_item = new System.Windows.Forms.ToolStripMenuItem();
            this.save_as_menu_item = new System.Windows.Forms.ToolStripMenuItem();
            this.close_file_menu_item = new System.Windows.Forms.ToolStripMenuItem();
            this.status_strip = new System.Windows.Forms.StatusStrip();
            this.progress_bar_item = new System.Windows.Forms.ToolStripProgressBar();
            this.status_label = new System.Windows.Forms.ToolStripStatusLabel();
            this.list_view = new System.Windows.Forms.ListView();
            this.original_column = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.new_column = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.modified_column = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.search_panel = new System.Windows.Forms.Panel();
            this.text_box = new System.Windows.Forms.TextBox();
            this.next_button = new System.Windows.Forms.Button();
            this.open_file_dialog = new System.Windows.Forms.OpenFileDialog();
            this.save_file_dialog = new System.Windows.Forms.SaveFileDialog();
            this.context_menu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.edit_menu_item = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_strip.SuspendLayout();
            this.status_strip.SuspendLayout();
            this.search_panel.SuspendLayout();
            this.context_menu.SuspendLayout();
            this.SuspendLayout();
            this.menu_strip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.load_menu_item,
            this.save_as_menu_item,
            this.close_file_menu_item});
            this.menu_strip.Location = new System.Drawing.Point(0, 0);
            this.menu_strip.Name = "menu_strip";
            this.menu_strip.Size = new System.Drawing.Size(800, 25);
            this.menu_strip.TabIndex = 0;
            this.menu_strip.Text = "menu_strip";
            this.load_menu_item.Name = "load_menu_item";
            this.load_menu_item.Size = new System.Drawing.Size(44, 21);
            this.load_menu_item.Text = "Load";
            this.load_menu_item.Click += new System.EventHandler(this.load_menu_item_click);
            this.save_as_menu_item.Name = "save_as_menu_item";
            this.save_as_menu_item.Size = new System.Drawing.Size(56, 21);
            this.save_as_menu_item.Text = "Save As";
            this.save_as_menu_item.Click += new System.EventHandler(this.save_as_menu_item_click);
            this.close_file_menu_item.Name = "close_file_menu_item";
            this.close_file_menu_item.Size = new System.Drawing.Size(68, 21);
            this.close_file_menu_item.Text = "Close File";
            this.close_file_menu_item.Click += new System.EventHandler(this.close_file_menu_item_click);
            this.status_strip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.progress_bar_item,
            this.status_label});
            this.status_strip.Location = new System.Drawing.Point(0, 428);
            this.status_strip.Name = "status_strip";
            this.status_strip.Size = new System.Drawing.Size(800, 22);
            this.status_strip.TabIndex = 2;
            this.status_strip.Text = "status_strip";
            this.progress_bar_item.Name = "progress_bar_item";
            this.progress_bar_item.Size = new System.Drawing.Size(100, 16);
            this.status_label.Name = "status_label";
            this.status_label.Size = new System.Drawing.Size(58, 17);
            this.status_label.Text = "Log";
            this.list_view.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.original_column,
            this.new_column,
            this.modified_column});
            this.list_view.Dock = System.Windows.Forms.DockStyle.Fill;
            this.list_view.FullRowSelect = true;
            this.list_view.GridLines = true;
            this.list_view.HideSelection = false;
            this.list_view.Location = new System.Drawing.Point(0, 47);
            this.list_view.MultiSelect = false;
            this.list_view.Name = "list_view";
            this.list_view.Size = new System.Drawing.Size(800, 381);
            this.list_view.TabIndex = 3;
            this.list_view.UseCompatibleStateImageBehavior = false;
            this.list_view.View = System.Windows.Forms.View.Details;
            this.list_view.MouseClick += new System.Windows.Forms.MouseEventHandler(this.list_view_mouse_click);
            this.list_view.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.list_view_mouse_double_click);
            this.original_column.Text = "Original String";
            this.original_column.Width = 152;
            this.new_column.Text = "New String";
            this.new_column.Width = 127;
            this.modified_column.Text = "Modified";
            this.modified_column.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.modified_column.Width = 148;
            this.search_panel.Controls.Add(this.text_box);
            this.search_panel.Controls.Add(this.next_button);
            this.search_panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.search_panel.Location = new System.Drawing.Point(0, 25);
            this.search_panel.Name = "search_panel";
            this.search_panel.Size = new System.Drawing.Size(800, 22);
            this.search_panel.TabIndex = 4;
            this.text_box.Dock = System.Windows.Forms.DockStyle.Fill;
            this.text_box.Location = new System.Drawing.Point(0, 0);
            this.text_box.Name = "text_box";
            this.text_box.Size = new System.Drawing.Size(725, 21);
            this.text_box.TabIndex = 1;
            this.text_box.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.text_box_key_press);
            this.next_button.Dock = System.Windows.Forms.DockStyle.Right;
            this.next_button.Location = new System.Drawing.Point(725, 0);
            this.next_button.Name = "next_button";
            this.next_button.Size = new System.Drawing.Size(75, 22);
            this.next_button.TabIndex = 0;
            this.next_button.Text = "Next";
            this.next_button.UseVisualStyleBackColor = true;
            this.next_button.Click += new System.EventHandler(this.next_button_click);
            this.open_file_dialog.FileName = "global-metadata.dat";
            this.open_file_dialog.Filter = "global-metadata.dat|global-metadata.dat|All Files|*.*";
            this.save_file_dialog.FileName = "global-metadata.dat";
            this.context_menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.edit_menu_item});
            this.context_menu.Name = "context_menu";
            this.context_menu.Size = new System.Drawing.Size(101, 26);
            this.edit_menu_item.Name = "edit_menu_item";
            this.edit_menu_item.Size = new System.Drawing.Size(100, 22);
            this.edit_menu_item.Text = "Edit";
            this.edit_menu_item.Click += new System.EventHandler(this.edit_menu_item_click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.list_view);
            this.Controls.Add(this.search_panel);
            this.Controls.Add(this.status_strip);
            this.Controls.Add(this.menu_strip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menu_strip;
            this.Name = "MainForm";
            this.Text = "MetadataStringEditor";
            this.menu_strip.ResumeLayout(false);
            this.menu_strip.PerformLayout();
            this.status_strip.ResumeLayout(false);
            this.status_strip.PerformLayout();
            this.search_panel.ResumeLayout(false);
            this.search_panel.PerformLayout();
            this.context_menu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip menu_strip;
        private System.Windows.Forms.ToolStripMenuItem load_menu_item;
        private System.Windows.Forms.ToolStripMenuItem save_as_menu_item;
        private System.Windows.Forms.ToolStripMenuItem close_file_menu_item;
        private System.Windows.Forms.StatusStrip status_strip;
        private System.Windows.Forms.ToolStripProgressBar progress_bar_item;
        private System.Windows.Forms.ToolStripStatusLabel status_label;
        private System.Windows.Forms.ListView list_view;
        private System.Windows.Forms.ColumnHeader original_column;
        private System.Windows.Forms.ColumnHeader new_column;
        private System.Windows.Forms.ColumnHeader modified_column;
        private System.Windows.Forms.Panel search_panel;
        private System.Windows.Forms.TextBox text_box;
        private System.Windows.Forms.Button next_button;
        private System.Windows.Forms.OpenFileDialog open_file_dialog;
        private System.Windows.Forms.SaveFileDialog save_file_dialog;
        private System.Windows.Forms.ContextMenuStrip context_menu;
        private System.Windows.Forms.ToolStripMenuItem edit_menu_item;
    }
}

