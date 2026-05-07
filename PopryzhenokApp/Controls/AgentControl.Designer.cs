namespace PopryzhenokApp.Controls;

partial class AgentControl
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
        this.picLogo = new System.Windows.Forms.PictureBox();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblSales = new System.Windows.Forms.Label();
        this.lblPhone = new System.Windows.Forms.Label();
        this.lblPriority = new System.Windows.Forms.Label();
        this.lblDiscount = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
        this.SuspendLayout();
        // 
        // picLogo
        // 
        this.picLogo.Location = new System.Drawing.Point(10, 10);
        this.picLogo.Name = "picLogo";
        this.picLogo.Size = new System.Drawing.Size(100, 100);
        this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        this.picLogo.TabIndex = 0;
        this.picLogo.TabStop = false;
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.Location = new System.Drawing.Point(120, 10);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(46, 23);
        this.lblTitle.TabIndex = 1;
        this.lblTitle.Text = "Title";
        // 
        // lblSales
        // 
        this.lblSales.AutoSize = true;
        this.lblSales.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblSales.Location = new System.Drawing.Point(120, 40);
        this.lblSales.Name = "lblSales";
        this.lblSales.Size = new System.Drawing.Size(44, 19);
        this.lblSales.TabIndex = 2;
        this.lblSales.Text = "Sales";
        // 
        // lblPhone
        // 
        this.lblPhone.AutoSize = true;
        this.lblPhone.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblPhone.Location = new System.Drawing.Point(120, 65);
        this.lblPhone.Name = "lblPhone";
        this.lblPhone.Size = new System.Drawing.Size(46, 19);
        this.lblPhone.TabIndex = 3;
        this.lblPhone.Text = "Phone";
        // 
        // lblPriority
        // 
        this.lblPriority.AutoSize = true;
        this.lblPriority.Font = new System.Drawing.Font("Comic Sans MS", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblPriority.Location = new System.Drawing.Point(120, 90);
        this.lblPriority.Name = "lblPriority";
        this.lblPriority.Size = new System.Drawing.Size(59, 19);
        this.lblPriority.TabIndex = 4;
        this.lblPriority.Text = "Priority";
        // 
        // lblDiscount
        // 
        this.lblDiscount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblDiscount.AutoSize = true;
        this.lblDiscount.Font = new System.Drawing.Font("Comic Sans MS", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblDiscount.Location = new System.Drawing.Point(550, 10);
        this.lblDiscount.Name = "lblDiscount";
        this.lblDiscount.Size = new System.Drawing.Size(45, 27);
        this.lblDiscount.TabIndex = 5;
        this.lblDiscount.Text = "10%";
        // 
        // AgentControl
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.Controls.Add(this.lblDiscount);
        this.Controls.Add(this.lblPriority);
        this.Controls.Add(this.lblPhone);
        this.Controls.Add(this.lblSales);
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this.picLogo);
        this.Name = "AgentControl";
        this.Size = new System.Drawing.Size(600, 120);
        ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    private System.Windows.Forms.PictureBox picLogo;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSales;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.Label lblPriority;
    private System.Windows.Forms.Label lblDiscount;
}
