namespace NetworkScanner.UI;

partial class Form1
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
        this.components = new System.ComponentModel.Container();
        this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
        this.networkLabel = new System.Windows.Forms.Label();
        this.networkTextBox = new System.Windows.Forms.TextBox();
        this.timeoutLabel = new System.Windows.Forms.Label();
        this.timeoutNumeric = new System.Windows.Forms.NumericUpDown();
        this.threadsLabel = new System.Windows.Forms.Label();
        this.threadsNumeric = new System.Windows.Forms.NumericUpDown();
        this.scanButton = new System.Windows.Forms.Button();
        this.exportCsvButton = new System.Windows.Forms.Button();
        this.exportJsonButton = new System.Windows.Forms.Button();
        this.exportHtmlButton = new System.Windows.Forms.Button();
        this.statusLabel = new System.Windows.Forms.Label();
        this.splitContainer = new System.Windows.Forms.SplitContainer();
        this.resultsGrid = new System.Windows.Forms.DataGridView();
        this.detailsGrid = new System.Windows.Forms.DataGridView();
        this.logBox = new System.Windows.Forms.RichTextBox();
        this.mainLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.timeoutNumeric)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.threadsNumeric)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
        this.splitContainer.Panel1.SuspendLayout();
        this.splitContainer.Panel2.SuspendLayout();
        this.splitContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.detailsGrid)).BeginInit();
        this.SuspendLayout();

        this.mainLayout.ColumnCount = 6;
        this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
        this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
        this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
        this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1F));
        this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.mainLayout.Padding = new System.Windows.Forms.Padding(16);
        this.mainLayout.RowCount = 5;
        this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
        this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));

        this.networkLabel.AutoSize = true;
        this.networkLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.networkLabel.Text = "Network";
        this.networkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.networkTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
        this.networkTextBox.Text = "192.168.1.0/24";

        this.timeoutLabel.AutoSize = true;
        this.timeoutLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.timeoutLabel.Text = "Timeout";
        this.timeoutLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.timeoutNumeric.Dock = System.Windows.Forms.DockStyle.Fill;
        this.timeoutNumeric.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
        this.timeoutNumeric.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
        this.timeoutNumeric.Value = new decimal(new int[] { 2000, 0, 0, 0 });

        this.threadsLabel.AutoSize = true;
        this.threadsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.threadsLabel.Text = "Threads";
        this.threadsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.threadsNumeric.Dock = System.Windows.Forms.DockStyle.Fill;
        this.threadsNumeric.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        this.threadsNumeric.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.threadsNumeric.Value = new decimal(new int[] { 100, 0, 0, 0 });

        this.scanButton.Dock = System.Windows.Forms.DockStyle.Fill;
        this.scanButton.Text = "Scan";
        this.scanButton.Click += new System.EventHandler(this.scanButton_Click);

        this.exportCsvButton.Dock = System.Windows.Forms.DockStyle.Fill;
        this.exportCsvButton.Text = "CSV";
        this.exportCsvButton.Click += new System.EventHandler(this.exportCsvButton_Click);

        this.exportJsonButton.Dock = System.Windows.Forms.DockStyle.Fill;
        this.exportJsonButton.Text = "JSON";
        this.exportJsonButton.Click += new System.EventHandler(this.exportJsonButton_Click);

        this.exportHtmlButton.Dock = System.Windows.Forms.DockStyle.Fill;
        this.exportHtmlButton.Text = "HTML";
        this.exportHtmlButton.Click += new System.EventHandler(this.exportHtmlButton_Click);

        this.statusLabel.AutoSize = true;
        this.statusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.statusLabel.Text = "Ready.";
        this.statusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;

        this.resultsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.resultsGrid.AllowUserToAddRows = false;
        this.resultsGrid.AllowUserToDeleteRows = false;
        this.resultsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.resultsGrid.ReadOnly = true;
        this.resultsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.resultsGrid.MultiSelect = false;
        this.resultsGrid.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.resultsGrid_DataBindingComplete);
        this.resultsGrid.SelectionChanged += new System.EventHandler(this.resultsGrid_SelectionChanged);

        this.detailsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this.detailsGrid.AllowUserToAddRows = false;
        this.detailsGrid.AllowUserToDeleteRows = false;
        this.detailsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.detailsGrid.ReadOnly = true;
        this.detailsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        this.logBox.Dock = System.Windows.Forms.DockStyle.Fill;
        this.logBox.ReadOnly = true;
        this.logBox.BackColor = System.Drawing.Color.White;
        this.logBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

        this.splitContainer.Panel1.Controls.Add(this.resultsGrid);
        this.splitContainer.Panel2.Controls.Add(this.detailsGrid);

        this.mainLayout.Controls.Add(this.networkLabel, 0, 0);
        this.mainLayout.Controls.Add(this.networkTextBox, 1, 0);
        this.mainLayout.Controls.Add(this.timeoutLabel, 2, 0);
        this.mainLayout.Controls.Add(this.timeoutNumeric, 3, 0);
        this.mainLayout.Controls.Add(this.threadsLabel, 0, 1);
        this.mainLayout.Controls.Add(this.threadsNumeric, 1, 1);
        this.mainLayout.Controls.Add(this.scanButton, 2, 1);
        this.mainLayout.Controls.Add(this.exportCsvButton, 3, 1);
        this.mainLayout.Controls.Add(this.exportJsonButton, 4, 1);
        this.mainLayout.Controls.Add(this.exportHtmlButton, 5, 1);
        this.mainLayout.Controls.Add(this.statusLabel, 0, 2);
        this.mainLayout.SetColumnSpan(this.statusLabel, 6);
        this.mainLayout.Controls.Add(this.splitContainer, 0, 3);
        this.mainLayout.SetColumnSpan(this.splitContainer, 6);
        this.mainLayout.Controls.Add(this.logBox, 0, 4);
        this.mainLayout.SetColumnSpan(this.logBox, 6);

        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1200, 780);
        this.Controls.Add(this.mainLayout);
        this.MinimumSize = new System.Drawing.Size(1000, 650);
        this.Text = "NetworkScanner";
        this.mainLayout.ResumeLayout(false);
        this.mainLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.timeoutNumeric)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.threadsNumeric)).EndInit();
        this.splitContainer.Panel1.ResumeLayout(false);
        this.splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
        this.splitContainer.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.detailsGrid)).EndInit();
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.TableLayoutPanel mainLayout;
    private System.Windows.Forms.Label networkLabel;
    private System.Windows.Forms.TextBox networkTextBox;
    private System.Windows.Forms.Label timeoutLabel;
    private System.Windows.Forms.NumericUpDown timeoutNumeric;
    private System.Windows.Forms.Label threadsLabel;
    private System.Windows.Forms.NumericUpDown threadsNumeric;
    private System.Windows.Forms.Button scanButton;
    private System.Windows.Forms.Button exportCsvButton;
    private System.Windows.Forms.Button exportJsonButton;
    private System.Windows.Forms.Button exportHtmlButton;
    private System.Windows.Forms.Label statusLabel;
    private System.Windows.Forms.SplitContainer splitContainer;
    private System.Windows.Forms.DataGridView resultsGrid;
    private System.Windows.Forms.DataGridView detailsGrid;
    private System.Windows.Forms.RichTextBox logBox;
}
