namespace PracticaBase
{
    partial class HelpForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Webview = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)Webview).BeginInit();
            SuspendLayout();
            // 
            // Webview
            // 
            Webview.AllowExternalDrop = true;
            Webview.CreationProperties = null;
            Webview.DefaultBackgroundColor = Color.White;
            Webview.Location = new Point(12, 12);
            Webview.Name = "Webview";
            Webview.Size = new Size(776, 406);
            Webview.TabIndex = 0;
            Webview.ZoomFactor = 1D;
            // 
            // HelpForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Webview);
            Name = "HelpForm";
            Text = "HelpForm";
            Load += HelpForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)Webview).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Web.WebView2.WinForms.WebView2 Webview;
    }
}