namespace FreeProject_Ob54
{
    partial class Overlay
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Overlay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(180, 55);
            this.Name = "Overlay";
            this.Text = "Overlay";
            this.Load += new System.EventHandler(this.Overlay_Load);
            this.ResumeLayout(false);
        }
    }
}