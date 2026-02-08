

namespace ClassCalc
{
    partial class ClassCalc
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
            this.Add = new System.Windows.Forms.Button();
            this.Diff = new System.Windows.Forms.Button();
            this.Mult = new System.Windows.Forms.Button();
            this.Div = new System.Windows.Forms.Button();
            this.Clear = new System.Windows.Forms.Button();
            this.FirstNumber = new System.Windows.Forms.TextBox();
            this.SecondNumber = new System.Windows.Forms.TextBox();
            this.Outcome = new System.Windows.Forms.TextBox();
            this.FirstNumberT = new System.Windows.Forms.Label();
            this.SecondNumberT = new System.Windows.Forms.Label();
            this.OutcomeT = new System.Windows.Forms.Label();
            this.Remainder = new System.Windows.Forms.TextBox();
            this.RemainderT = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Add
            // 
            this.Add.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Add.Location = new System.Drawing.Point(12, 9);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(68, 46);
            this.Add.TabIndex = 0;
            this.Add.Text = "+";
            this.Add.UseVisualStyleBackColor = false;
            this.Add.Click += new System.EventHandler(this.button_Click_Add);
            // 
            // Diff
            // 
            this.Diff.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Diff.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Diff.Location = new System.Drawing.Point(12, 49);
            this.Diff.Name = "Diff";
            this.Diff.Size = new System.Drawing.Size(68, 49);
            this.Diff.TabIndex = 1;
            this.Diff.Text = "-";
            this.Diff.UseVisualStyleBackColor = false;
            this.Diff.Click += new System.EventHandler(this.button_Click_Diff);
            // 
            // Mult
            // 
            this.Mult.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.Mult.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mult.Location = new System.Drawing.Point(10, 104);
            this.Mult.Name = "Mult";
            this.Mult.Size = new System.Drawing.Size(68, 51);
            this.Mult.TabIndex = 2;
            this.Mult.Text = "x";
            this.Mult.UseVisualStyleBackColor = false;
            this.Mult.Click += new System.EventHandler(this.button_Click_Multi);
            // 
            // Div
            // 
            this.Div.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Div.Location = new System.Drawing.Point(12, 150);
            this.Div.Name = "Div";
            this.Div.Size = new System.Drawing.Size(66, 45);
            this.Div.TabIndex = 3;
            this.Div.Text = "/";
            this.Div.UseVisualStyleBackColor = true;
            this.Div.Click += new System.EventHandler(this.button_Click_Div);
            // 
            // Clear
            // 
            this.Clear.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.Clear.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Clear.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Clear.Location = new System.Drawing.Point(336, 109);
            this.Clear.Name = "Clear";
            this.Clear.Size = new System.Drawing.Size(112, 57);
            this.Clear.TabIndex = 4;
            this.Clear.Text = "Clear";
            this.Clear.UseVisualStyleBackColor = false;
            this.Clear.Click += new System.EventHandler(this.button_Click_Clear);
            // 
            // FirstNumber
            // 
            this.FirstNumber.Location = new System.Drawing.Point(122, 37);
            this.FirstNumber.Name = "FirstNumber";
            this.FirstNumber.Size = new System.Drawing.Size(121, 26);
            this.FirstNumber.TabIndex = 5;
            this.FirstNumber.Text = "0";
            this.FirstNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // SecondNumber
            // 
            this.SecondNumber.Location = new System.Drawing.Point(122, 93);
            this.SecondNumber.Name = "SecondNumber";
            this.SecondNumber.Size = new System.Drawing.Size(121, 26);
            this.SecondNumber.TabIndex = 6;
            this.SecondNumber.Text = "0";
            this.SecondNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // Outcome
            // 
            this.Outcome.Location = new System.Drawing.Point(270, 72);
            this.Outcome.Name = "Outcome";
            this.Outcome.Size = new System.Drawing.Size(89, 26);
            this.Outcome.TabIndex = 7;
            this.Outcome.Text = "0";
            this.Outcome.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // FirstNumberT
            // 
            this.FirstNumberT.AutoSize = true;
            this.FirstNumberT.Location = new System.Drawing.Point(143, 9);
            this.FirstNumberT.Name = "FirstNumberT";
            this.FirstNumberT.Size = new System.Drawing.Size(100, 20);
            this.FirstNumberT.TabIndex = 9;
            this.FirstNumberT.Text = "First Number";
            // 
            // SecondNumberT
            // 
            this.SecondNumberT.AutoSize = true;
            this.SecondNumberT.Location = new System.Drawing.Point(119, 66);
            this.SecondNumberT.Name = "SecondNumberT";
            this.SecondNumberT.Size = new System.Drawing.Size(124, 20);
            this.SecondNumberT.TabIndex = 10;
            this.SecondNumberT.Text = "Second Number";
            // 
            // OutcomeT
            // 
            this.OutcomeT.AutoSize = true;
            this.OutcomeT.Location = new System.Drawing.Point(285, 49);
            this.OutcomeT.Name = "OutcomeT";
            this.OutcomeT.Size = new System.Drawing.Size(74, 20);
            this.OutcomeT.TabIndex = 11;
            this.OutcomeT.Text = "Outcome";
            // 
            // Remainder
            // 
            this.Remainder.Location = new System.Drawing.Point(383, 72);
            this.Remainder.Name = "Remainder";
            this.Remainder.Size = new System.Drawing.Size(83, 26);
            this.Remainder.TabIndex = 12;
            this.Remainder.Text = "0";
            this.Remainder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // RemainderT
            // 
            this.RemainderT.AutoSize = true;
            this.RemainderT.Location = new System.Drawing.Point(379, 49);
            this.RemainderT.Name = "RemainderT";
            this.RemainderT.Size = new System.Drawing.Size(87, 20);
            this.RemainderT.TabIndex = 13;
            this.RemainderT.Text = "Remainder";
            // 
            // ClassCalc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 225);
            this.Controls.Add(this.RemainderT);
            this.Controls.Add(this.Remainder);
            this.Controls.Add(this.OutcomeT);
            this.Controls.Add(this.SecondNumberT);
            this.Controls.Add(this.FirstNumberT);
            this.Controls.Add(this.Outcome);
            this.Controls.Add(this.SecondNumber);
            this.Controls.Add(this.FirstNumber);
            this.Controls.Add(this.Clear);
            this.Controls.Add(this.Div);
            this.Controls.Add(this.Mult);
            this.Controls.Add(this.Diff);
            this.Controls.Add(this.Add);
            this.Name = "ClassCalc";
            this.Text = "ClassCalc";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.Button Diff;
        private System.Windows.Forms.Button Mult;
        private System.Windows.Forms.Button Div;
        private System.Windows.Forms.Button Clear;
        private System.Windows.Forms.TextBox FirstNumber;
        private System.Windows.Forms.TextBox SecondNumber;
        private System.Windows.Forms.TextBox Outcome;
      //  private System.Windows.Forms.TextBox Remainder;
        private System.Windows.Forms.Label FirstNumberT;
        private System.Windows.Forms.Label SecondNumberT;
        private System.Windows.Forms.Label OutcomeT;
        private System.Windows.Forms.TextBox Remainder;
        private System.Windows.Forms.Label RemainderT;
        //  private System.Windows.Forms.Label Remainder;
    }
}

