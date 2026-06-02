namespace StadiumSeatingForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            RevenueABox = new TextBox();
            TicketsGroup = new GroupBox();
            TicketCBox = new TextBox();
            TicketBBox = new TextBox();
            TicketCLabel = new Label();
            TicketBLabel = new Label();
            TicketALabel = new Label();
            TicketABox = new TextBox();
            TicketInstructions = new Label();
            RevenueGroup = new GroupBox();
            TotalBox = new TextBox();
            TotalLabel = new Label();
            RevenueCBox = new TextBox();
            RevenueBBox = new TextBox();
            RevenueCLabel = new Label();
            RevenueBLabel = new Label();
            RevenueALabel = new Label();
            CalculateButton = new Button();
            ClearButton = new Button();
            ExitButton = new Button();
            TicketsGroup.SuspendLayout();
            RevenueGroup.SuspendLayout();
            SuspendLayout();
            // 
            // RevenueABox
            // 
            RevenueABox.Location = new Point(72, 28);
            RevenueABox.Name = "RevenueABox";
            RevenueABox.ReadOnly = true;
            RevenueABox.Size = new Size(100, 23);
            RevenueABox.TabIndex = 1;
            // 
            // TicketsGroup
            // 
            TicketsGroup.Controls.Add(TicketCBox);
            TicketsGroup.Controls.Add(TicketBBox);
            TicketsGroup.Controls.Add(TicketCLabel);
            TicketsGroup.Controls.Add(TicketBLabel);
            TicketsGroup.Controls.Add(TicketALabel);
            TicketsGroup.Controls.Add(TicketABox);
            TicketsGroup.Controls.Add(TicketInstructions);
            TicketsGroup.Location = new Point(12, 12);
            TicketsGroup.Name = "TicketsGroup";
            TicketsGroup.Size = new Size(215, 166);
            TicketsGroup.TabIndex = 0;
            TicketsGroup.TabStop = false;
            TicketsGroup.Text = "Tickets Sold";
            // 
            // TicketCBox
            // 
            TicketCBox.Location = new Point(74, 125);
            TicketCBox.Name = "TicketCBox";
            TicketCBox.Size = new Size(100, 23);
            TicketCBox.TabIndex = 6;
            // 
            // TicketBBox
            // 
            TicketBBox.Location = new Point(74, 97);
            TicketBBox.Name = "TicketBBox";
            TicketBBox.Size = new Size(100, 23);
            TicketBBox.TabIndex = 5;
            // 
            // TicketCLabel
            // 
            TicketCLabel.AutoSize = true;
            TicketCLabel.Location = new Point(20, 128);
            TicketCLabel.Name = "TicketCLabel";
            TicketCLabel.Size = new Size(48, 15);
            TicketCLabel.TabIndex = 4;
            TicketCLabel.Text = "Class C:";
            // 
            // TicketBLabel
            // 
            TicketBLabel.AutoSize = true;
            TicketBLabel.Location = new Point(21, 100);
            TicketBLabel.Name = "TicketBLabel";
            TicketBLabel.Size = new Size(47, 15);
            TicketBLabel.TabIndex = 3;
            TicketBLabel.Text = "Class B:";
            // 
            // TicketALabel
            // 
            TicketALabel.AutoSize = true;
            TicketALabel.Location = new Point(20, 71);
            TicketALabel.Name = "TicketALabel";
            TicketALabel.Size = new Size(48, 15);
            TicketALabel.TabIndex = 2;
            TicketALabel.Text = "Class A:";
            // 
            // TicketABox
            // 
            TicketABox.Location = new Point(74, 68);
            TicketABox.Name = "TicketABox";
            TicketABox.Size = new Size(100, 23);
            TicketABox.TabIndex = 1;
            // 
            // TicketInstructions
            // 
            TicketInstructions.Location = new Point(16, 28);
            TicketInstructions.Name = "TicketInstructions";
            TicketInstructions.Size = new Size(183, 37);
            TicketInstructions.TabIndex = 0;
            TicketInstructions.Text = "Enter the number of tickets sold for each class of seats.";
            // 
            // RevenueGroup
            // 
            RevenueGroup.Controls.Add(TotalBox);
            RevenueGroup.Controls.Add(TotalLabel);
            RevenueGroup.Controls.Add(RevenueCBox);
            RevenueGroup.Controls.Add(RevenueBBox);
            RevenueGroup.Controls.Add(RevenueCLabel);
            RevenueGroup.Controls.Add(RevenueBLabel);
            RevenueGroup.Controls.Add(RevenueALabel);
            RevenueGroup.Controls.Add(RevenueABox);
            RevenueGroup.Location = new Point(233, 12);
            RevenueGroup.Name = "RevenueGroup";
            RevenueGroup.Size = new Size(215, 166);
            RevenueGroup.TabIndex = 7;
            RevenueGroup.TabStop = false;
            RevenueGroup.Text = "Revenue Generated";
            // 
            // TotalBox
            // 
            TotalBox.Location = new Point(72, 114);
            TotalBox.Name = "TotalBox";
            TotalBox.ReadOnly = true;
            TotalBox.Size = new Size(100, 23);
            TotalBox.TabIndex = 8;
            // 
            // TotalLabel
            // 
            TotalLabel.AutoSize = true;
            TotalLabel.Location = new Point(31, 117);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(35, 15);
            TotalLabel.TabIndex = 7;
            TotalLabel.Text = "Total:";
            // 
            // RevenueCBox
            // 
            RevenueCBox.Location = new Point(72, 85);
            RevenueCBox.Name = "RevenueCBox";
            RevenueCBox.ReadOnly = true;
            RevenueCBox.Size = new Size(100, 23);
            RevenueCBox.TabIndex = 6;
            // 
            // RevenueBBox
            // 
            RevenueBBox.Location = new Point(72, 57);
            RevenueBBox.Name = "RevenueBBox";
            RevenueBBox.ReadOnly = true;
            RevenueBBox.Size = new Size(100, 23);
            RevenueBBox.TabIndex = 5;
            // 
            // RevenueCLabel
            // 
            RevenueCLabel.AutoSize = true;
            RevenueCLabel.Location = new Point(18, 88);
            RevenueCLabel.Name = "RevenueCLabel";
            RevenueCLabel.Size = new Size(48, 15);
            RevenueCLabel.TabIndex = 4;
            RevenueCLabel.Text = "Class C:";
            // 
            // RevenueBLabel
            // 
            RevenueBLabel.AutoSize = true;
            RevenueBLabel.Location = new Point(19, 60);
            RevenueBLabel.Name = "RevenueBLabel";
            RevenueBLabel.Size = new Size(47, 15);
            RevenueBLabel.TabIndex = 3;
            RevenueBLabel.Text = "Class B:";
            // 
            // RevenueALabel
            // 
            RevenueALabel.AutoSize = true;
            RevenueALabel.Location = new Point(18, 31);
            RevenueALabel.Name = "RevenueALabel";
            RevenueALabel.Size = new Size(48, 15);
            RevenueALabel.TabIndex = 2;
            RevenueALabel.Text = "Class A:";
            // 
            // CalculateButton
            // 
            CalculateButton.Location = new Point(123, 193);
            CalculateButton.Name = "CalculateButton";
            CalculateButton.Size = new Size(68, 54);
            CalculateButton.TabIndex = 8;
            CalculateButton.Text = "Calculate Revenue";
            CalculateButton.UseVisualStyleBackColor = true;
            CalculateButton.Click += CalculateButton_Click;
            // 
            // ClearButton
            // 
            ClearButton.Location = new Point(197, 193);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(68, 54);
            ClearButton.TabIndex = 9;
            ClearButton.Text = "Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(271, 193);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(68, 54);
            ExitButton.TabIndex = 10;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 261);
            Controls.Add(ExitButton);
            Controls.Add(ClearButton);
            Controls.Add(CalculateButton);
            Controls.Add(RevenueGroup);
            Controls.Add(TicketsGroup);
            Name = "Form1";
            Text = "Stadium Seating Form";
            TicketsGroup.ResumeLayout(false);
            TicketsGroup.PerformLayout();
            RevenueGroup.ResumeLayout(false);
            RevenueGroup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox TicketsGroup;
        private Label TicketInstructions;
        private TextBox TicketABox;
        private TextBox TicketCBox;
        private TextBox TicketBBox;
        private Label TicketCLabel;
        private Label TicketBLabel;
        private Label TicketALabel;
        private GroupBox RevenueGroup;
        private TextBox RevenueCBox;
        private TextBox RevenueBBox;
        private Label RevenueCLabel;
        private Label RevenueBLabel;
        private Label RevenueALabel;
        private TextBox TotalBox;
        private Label TotalLabel;
        private Button CalculateButton;
        private Button ClearButton;
        private Button ExitButton;
        private TextBox RevenueABox;
    }
}
