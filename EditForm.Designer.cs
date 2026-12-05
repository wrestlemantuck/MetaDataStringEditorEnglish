namespace MetaDataStringEditor {
    partial class EditForm {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent() {
            this.text_box = new System.Windows.Forms.TextBox();
            this.save_button = new System.Windows.Forms.Button();
            this.discard_button = new System.Windows.Forms.Button();
            this.revert_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.text_box.Location = new System.Drawing.Point(13, 13);
            this.text_box.Multiline = true;
            this.text_box.Name = "text_box";
            this.text_box.Size = new System.Drawing.Size(332, 203);
            this.text_box.TabIndex = 0;
            this.save_button.Location = new System.Drawing.Point(270, 230);
            this.save_button.Name = "Save";
            this.save_button.Size = new System.Drawing.Size(75, 23);
            this.save_button.TabIndex = 1;
            this.save_button.Text = "Save";
            this.save_button.UseVisualStyleBackColor = true;
            this.save_button.Click += new System.EventHandler(this.save_button_click);
            this.discard_button.Location = new System.Drawing.Point(173, 230);
            this.discard_button.Name = "discard Changes";
            this.discard_button.Size = new System.Drawing.Size(91, 23);
            this.discard_button.TabIndex = 2;
            this.discard_button.Text = "discard Changes";
            this.discard_button.UseVisualStyleBackColor = true;
            this.discard_button.Click += new System.EventHandler(this.discard_button_click);
            this.revert_button.Location = new System.Drawing.Point(62, 230);
            this.revert_button.Name = "Revert String";
            this.revert_button.Size = new System.Drawing.Size(105, 23);
            this.revert_button.TabIndex = 3;
            this.revert_button.Text = "Revert String";
            this.revert_button.UseVisualStyleBackColor = true;
            this.revert_button.Click += new System.EventHandler(this.revert_button_click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(357, 265);
            this.Controls.Add(this.revert_button);
            this.Controls.Add(this.discard_button);
            this.Controls.Add(this.save_button);
            this.Controls.Add(this.text_box);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditForm";
            this.ShowIcon = false;
            this.Text = "EditForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.TextBox text_box;
        private System.Windows.Forms.Button save_button;
        private System.Windows.Forms.Button discard_button;
        private System.Windows.Forms.Button revert_button;
    }
}