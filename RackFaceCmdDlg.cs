using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using Inventor;

namespace CustomCommand
{
	internal class RackFaceCmdDlg : System.Windows.Forms.Form
	{
		public System.Windows.Forms.CheckBox checkBoxFace;
		public System.Windows.Forms.CheckBox checkBoxDirection;
		private System.Windows.Forms.Button buttonHelp;
		public System.Windows.Forms.Button buttonOK;
		private System.Windows.Forms.Button buttonCancel;
		private System.Windows.Forms.GroupBox groupBoxRackParams;
		private System.Windows.Forms.GroupBox groupBoxExtents;
		private System.Windows.Forms.RadioButton radioButtonNegativeExtent;
		private System.Windows.Forms.RadioButton radioButtonPositiveExtent;
		private System.Windows.Forms.RadioButton radioButtonSymmetricExtent;
		private System.Windows.Forms.TextBox textBoxNumOfTeeth;
		private System.Windows.Forms.TextBox textBoxHeight;
		private System.Windows.Forms.TextBox textBoxWidth;
		private System.Windows.Forms.TextBox textBoxExtentsEdit;
		private System.Windows.Forms.Label labelWidth;
		private System.Windows.Forms.Label labelHeight;
		private System.Windows.Forms.Label labelTeeth;
		private System.Windows.Forms.Label labelFace;
		private System.Windows.Forms.Label labelDirection;	
		private System.Windows.Forms.ToolTip toolTip;
		
		public string m_rackHeight;
		public string m_rackWidth;
		public string m_noTeeth;
		public string m_rackExtents;
		public int m_rackExtentsDirection;
		
		private Inventor.Application m_application;
		private RackFaceCmd m_rackFaceCmd;
		private System.ComponentModel.IContainer components;

		public RackFaceCmdDlg(Inventor.Application application, RackFaceCmd rackFaceCmd)
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();
			
			m_application = application;
			m_rackFaceCmd = rackFaceCmd;
		
			m_rackHeight = "0.1";
			m_rackWidth = "0.50";
			m_noTeeth = "5";
			m_rackExtents = "1.0";
			m_rackExtentsDirection = 0;

			buttonOK.Enabled = false;
			checkBoxFace.Checked = true;

			radioButtonNegativeExtent.Checked = true;
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			components = new Container();
			ComponentResourceManager resources = new ComponentResourceManager(typeof(RackFaceCmdDlg));
			checkBoxFace = new CheckBox();
			checkBoxDirection = new CheckBox();
			buttonHelp = new Button();
			buttonOK = new Button();
			buttonCancel = new Button();
			groupBoxRackParams = new GroupBox();
			labelWidth = new Label();
			labelHeight = new Label();
			labelTeeth = new Label();
			groupBoxExtents = new GroupBox();
			radioButtonSymmetricExtent = new RadioButton();
			radioButtonPositiveExtent = new RadioButton();
			radioButtonNegativeExtent = new RadioButton();
			textBoxExtentsEdit = new System.Windows.Forms.TextBox();
			textBoxWidth = new System.Windows.Forms.TextBox();
			textBoxHeight = new System.Windows.Forms.TextBox();
			textBoxNumOfTeeth = new System.Windows.Forms.TextBox();
			labelFace = new Label();
			labelDirection = new Label();
			toolTip = new ToolTip(components);
			groupBoxRackParams.SuspendLayout();
			groupBoxExtents.SuspendLayout();
			SuspendLayout();
			// 
			// checkBoxFace
			// 
			checkBoxFace.Appearance = Appearance.Button;
			checkBoxFace.Image = (Image)resources.GetObject("checkBoxFace.Image");
			checkBoxFace.Location = new System.Drawing.Point(18, 20);
			checkBoxFace.Name = "checkBoxFace";
			checkBoxFace.Size = new Size(35, 30);
			checkBoxFace.TabIndex = 0;
			checkBoxFace.Click += OnSelectRackFaceButton;
			// 
			// checkBoxDirection
			// 
			checkBoxDirection.Appearance = Appearance.Button;
			checkBoxDirection.Image = (Image)resources.GetObject("checkBoxDirection.Image");
			checkBoxDirection.Location = new System.Drawing.Point(18, 69);
			checkBoxDirection.Name = "checkBoxDirection";
			checkBoxDirection.Size = new Size(35, 31);
			checkBoxDirection.TabIndex = 1;
			checkBoxDirection.Click += OnSelectRackDirectionButton;
			// 
			// buttonHelp
			// 
			buttonHelp.Image = (Image)resources.GetObject("buttonHelp.Image");
			buttonHelp.Location = new System.Drawing.Point(18, 225);
			buttonHelp.Name = "buttonHelp";
			buttonHelp.Size = new Size(35, 31);
			buttonHelp.TabIndex = 2;
			buttonHelp.Click += OnHelpButton;
			// 
			// buttonOK
			// 
			buttonOK.Location = new System.Drawing.Point(191, 228);
			buttonOK.Name = "buttonOK";
			buttonOK.Size = new Size(90, 28);
			buttonOK.TabIndex = 3;
			buttonOK.Text = "OK";
			buttonOK.Click += OnOK;
			// 
			// buttonCancel
			// 
			buttonCancel.Location = new System.Drawing.Point(306, 228);
			buttonCancel.Name = "buttonCancel";
			buttonCancel.Size = new Size(90, 28);
			buttonCancel.TabIndex = 4;
			buttonCancel.Text = "Cancel";
			buttonCancel.Click += OnCancel;
			// 
			// groupBoxRackParams
			// 
			groupBoxRackParams.Controls.Add(labelWidth);
			groupBoxRackParams.Controls.Add(labelHeight);
			groupBoxRackParams.Controls.Add(labelTeeth);
			groupBoxRackParams.Controls.Add(groupBoxExtents);
			groupBoxRackParams.Controls.Add(textBoxWidth);
			groupBoxRackParams.Controls.Add(textBoxHeight);
			groupBoxRackParams.Controls.Add(textBoxNumOfTeeth);
			groupBoxRackParams.Location = new System.Drawing.Point(127, 17);
			groupBoxRackParams.Name = "groupBoxRackParams";
			groupBoxRackParams.Size = new Size(269, 193);
			groupBoxRackParams.TabIndex = 0;
			groupBoxRackParams.TabStop = false;
			groupBoxRackParams.Text = "Rack Parameters";
			// 
			// labelWidth
			// 
			labelWidth.Location = new System.Drawing.Point(38, 103);
			labelWidth.Name = "labelWidth";
			labelWidth.Size = new Size(77, 25);
			labelWidth.TabIndex = 6;
			labelWidth.Text = "Width";
			// 
			// labelHeight
			// 
			labelHeight.Location = new System.Drawing.Point(38, 65);
			labelHeight.Name = "labelHeight";
			labelHeight.Size = new Size(77, 25);
			labelHeight.TabIndex = 5;
			labelHeight.Text = "Height";
			// 
			// labelTeeth
			// 
			labelTeeth.Location = new System.Drawing.Point(38, 27);
			labelTeeth.Name = "labelTeeth";
			labelTeeth.Size = new Size(77, 25);
			labelTeeth.TabIndex = 4;
			labelTeeth.Text = "No. of teeth";
			// 
			// groupBoxExtents
			// 
			groupBoxExtents.Controls.Add(radioButtonSymmetricExtent);
			groupBoxExtents.Controls.Add(radioButtonPositiveExtent);
			groupBoxExtents.Controls.Add(radioButtonNegativeExtent);
			groupBoxExtents.Controls.Add(textBoxExtentsEdit);
			groupBoxExtents.Location = new System.Drawing.Point(10, 133);
			groupBoxExtents.Name = "groupBoxExtents";
			groupBoxExtents.Size = new Size(252, 52);
			groupBoxExtents.TabIndex = 3;
			groupBoxExtents.TabStop = false;
			groupBoxExtents.Text = "Extents";
			// 
			// radioButtonSymmetricExtent
			// 
			radioButtonSymmetricExtent.Appearance = Appearance.Button;
			radioButtonSymmetricExtent.Image = (Image)resources.GetObject("radioButtonSymmetricExtent.Image");
			radioButtonSymmetricExtent.Location = new System.Drawing.Point(209, 15);
			radioButtonSymmetricExtent.Name = "radioButtonSymmetricExtent";
			radioButtonSymmetricExtent.Size = new Size(35, 29);
			radioButtonSymmetricExtent.TabIndex = 3;
			toolTip.SetToolTip(radioButtonSymmetricExtent, "Symmetric");
			radioButtonSymmetricExtent.Click += OnRackSymmetricExtentsButton;
			// 
			// radioButtonPositiveExtent
			// 
			radioButtonPositiveExtent.Appearance = Appearance.Button;
			radioButtonPositiveExtent.Image = (Image)resources.GetObject("radioButtonPositiveExtent.Image");
			radioButtonPositiveExtent.Location = new System.Drawing.Point(173, 15);
			radioButtonPositiveExtent.Name = "radioButtonPositiveExtent";
			radioButtonPositiveExtent.Size = new Size(35, 29);
			radioButtonPositiveExtent.TabIndex = 2;
			toolTip.SetToolTip(radioButtonPositiveExtent, "Positive");
			radioButtonPositiveExtent.Click += OnRackPositiveExtentsButton;
			// 
			// radioButtonNegativeExtent
			// 
			radioButtonNegativeExtent.Appearance = Appearance.Button;
			radioButtonNegativeExtent.Image = (Image)resources.GetObject("radioButtonNegativeExtent.Image");
			radioButtonNegativeExtent.Location = new System.Drawing.Point(137, 15);
			radioButtonNegativeExtent.Name = "radioButtonNegativeExtent";
			radioButtonNegativeExtent.Size = new Size(35, 29);
			radioButtonNegativeExtent.TabIndex = 1;
			toolTip.SetToolTip(radioButtonNegativeExtent, "Negative");
			radioButtonNegativeExtent.Click += OnRackNegativeExtentsButton;
			// 
			// textBoxExtentsEdit
			// 
			textBoxExtentsEdit.AcceptsTab = true;
			textBoxExtentsEdit.Location = new System.Drawing.Point(8, 17);
			textBoxExtentsEdit.Name = "textBoxExtentsEdit";
			textBoxExtentsEdit.Size = new Size(120, 23);
			textBoxExtentsEdit.TabIndex = 3;
			textBoxExtentsEdit.Text = "1.0";
			textBoxExtentsEdit.TextChanged += OnChangeRackExtentsEdit;
			// 
			// textBoxWidth
			// 
			textBoxWidth.AcceptsTab = true;
			textBoxWidth.Location = new System.Drawing.Point(124, 102);
			textBoxWidth.Name = "textBoxWidth";
			textBoxWidth.Size = new Size(136, 23);
			textBoxWidth.TabIndex = 2;
			textBoxWidth.Text = "0.50";
			textBoxWidth.TextChanged += OnChangeRackWidthEdit;
			// 
			// textBoxHeight
			// 
			textBoxHeight.AcceptsTab = true;
			textBoxHeight.Location = new System.Drawing.Point(124, 64);
			textBoxHeight.Name = "textBoxHeight";
			textBoxHeight.Size = new Size(136, 23);
			textBoxHeight.TabIndex = 1;
			textBoxHeight.Text = "0.1";
			textBoxHeight.TextChanged += OnChangeRackHeightEdit;
			// 
			// textBoxNumOfTeeth
			// 
			textBoxNumOfTeeth.AcceptsTab = true;
			textBoxNumOfTeeth.Location = new System.Drawing.Point(124, 26);
			textBoxNumOfTeeth.Name = "textBoxNumOfTeeth";
			textBoxNumOfTeeth.Size = new Size(136, 23);
			textBoxNumOfTeeth.TabIndex = 0;
			textBoxNumOfTeeth.Text = "5";
			textBoxNumOfTeeth.TextChanged += OnChangeTeethNumberEdit;
			// 
			// labelFace
			// 
			labelFace.Location = new System.Drawing.Point(60, 18);
			labelFace.Name = "labelFace";
			labelFace.Size = new Size(38, 29);
			labelFace.TabIndex = 6;
			labelFace.Text = "Face";
			// 
			// labelDirection
			// 
			labelDirection.Location = new System.Drawing.Point(60, 68);
			labelDirection.Name = "labelDirection";
			labelDirection.Size = new Size(61, 28);
			labelDirection.TabIndex = 7;
			labelDirection.Text = "Direction";
			// 
			// RackFaceCmdDlg
			// 
			AutoScaleBaseSize = new Size(6, 16);
			ClientSize = new Size(408, 266);
			Controls.Add(labelDirection);
			Controls.Add(labelFace);
			Controls.Add(groupBoxRackParams);
			Controls.Add(buttonCancel);
			Controls.Add(buttonOK);
			Controls.Add(buttonHelp);
			Controls.Add(checkBoxDirection);
			Controls.Add(checkBoxFace);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			KeyPreview = true;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "RackFaceCmdDlg";
			Text = "Rack Face";
			Closed += OnClose;
			KeyPress += RackFaceCmdDlg_KeyPress;
			groupBoxRackParams.ResumeLayout(false);
			groupBoxRackParams.PerformLayout();
			groupBoxExtents.ResumeLayout(false);
			groupBoxExtents.PerformLayout();
			ResumeLayout(false);

		}
		#endregion

		private void RackFaceCmdDlg_KeyPress(object sender, KeyPressEventArgs e)
		{
			//"Esc" key cancels command
			if (e.KeyChar == 27)
			{
				m_rackFaceCmd.StopCommand();
			}
		}

		private void OnSelectRackDirectionButton(object sender, System.EventArgs e)
		{
			//disable rack face selection button
			checkBoxFace.Checked = false;

			//if selected then start direction selection
			if (checkBoxDirection.Checked)
			{
				m_rackFaceCmd.EnableInteraction();
			}
			else
			{
				m_rackFaceCmd.DisableInteraction();
			}
		}

		private void OnSelectRackFaceButton(object sender, System.EventArgs e)
		{
			//disable rack direction selection button
			checkBoxDirection.Checked = false;

			//if selected then start face selection
			if (checkBoxFace.Checked)
			{
				m_rackFaceCmd.EnableInteraction();
			}
			else
			{
				m_rackFaceCmd.DisableInteraction();
			}	
		}

		private void OnChangeTeethNumberEdit(object sender, System.EventArgs e)
		{
			//reject invalid input
			if (!ValidateIntInput(textBoxNumOfTeeth.Text.Trim()))
			{
				textBoxNumOfTeeth.ForeColor = System.Drawing.Color.Red;
				buttonOK.Enabled = false;
			}
			else //input for this parameter is validated
			{
				textBoxNumOfTeeth.ForeColor = System.Drawing.Color.Black;
				m_noTeeth = textBoxNumOfTeeth.Text;					
				m_rackFaceCmd.UpdateCommandStatus();
			}
		}

		private void OnChangeRackHeightEdit(object sender, System.EventArgs e)
		{
            double dHeight = m_rackFaceCmd.GetValueFromExpression(textBoxHeight.Text.Trim());
			//reject invalid input
            if (!ValidateFloatInput(dHeight.ToString()))
			{
				textBoxHeight.ForeColor = System.Drawing.Color.Red;
				buttonOK.Enabled = false;
			}
			else //input for this parameter is validated
			{
				textBoxHeight.ForeColor = System.Drawing.Color.Black;
				m_rackHeight = textBoxHeight.Text;			
				m_rackFaceCmd.UpdateCommandStatus();
			}			
		}

		private void OnChangeRackWidthEdit(object sender, System.EventArgs e)
		{
            double dWidth = m_rackFaceCmd.GetValueFromExpression(textBoxWidth.Text.Trim());
			//reject invalid input
            if (!ValidateFloatInput(dWidth.ToString()))
			{
				textBoxWidth.ForeColor = System.Drawing.Color.Red;
				buttonOK.Enabled = false;
			}
			else //input for this parameter is validated
			{
				textBoxWidth.ForeColor = System.Drawing.Color.Black;
				m_rackWidth = textBoxWidth.Text;							
				m_rackFaceCmd.UpdateCommandStatus();
			}	
		}

		private void OnChangeRackExtentsEdit(object sender, System.EventArgs e)
		{
            double dExtent = m_rackFaceCmd.GetValueFromExpression(textBoxExtentsEdit.Text.Trim());
			//reject invalid input
            if (!ValidateFloatInput(dExtent.ToString()))
			{
				textBoxExtentsEdit.ForeColor = System.Drawing.Color.Red;
				buttonOK.Enabled = false;
			}
			else
			{
				//input for this parameter is validated
				textBoxExtentsEdit.ForeColor = System.Drawing.Color.Black;
				m_rackExtents = textBoxExtentsEdit.Text;							
				m_rackFaceCmd.UpdateCommandStatus();
			}		
		}

		private void OnRackNegativeExtentsButton(object sender, System.EventArgs e)
		{
			m_rackExtentsDirection = 0;
			m_rackFaceCmd.UpdateCommandStatus();
		}

		private void OnRackPositiveExtentsButton(object sender, System.EventArgs e)
		{
			m_rackExtentsDirection = 1;
			m_rackFaceCmd.UpdateCommandStatus();
		}

		private void OnRackSymmetricExtentsButton(object sender, System.EventArgs e)
		{
			m_rackExtentsDirection = 2;
			m_rackFaceCmd.UpdateCommandStatus();
		}

		private void OnOK(object sender, System.EventArgs e)
		{
			m_rackFaceCmd.ExecuteCommand();
		}

		private void OnCancel(object sender, System.EventArgs e)
		{
			m_rackFaceCmd.StopCommand();
		}

		private void OnClose(object sender, System.EventArgs e)
		{
			m_rackFaceCmd.StopCommand();
		}

		private void OnHelpButton(object sender, System.EventArgs e)
		{
			//get the help manager object and display the start page of the "Inventor API" help
			m_application.HelpManager.DisplayHelpTopic("ADMAPI_12_0.chm", "");
		}

		private bool ValidateIntInput(string input)
		{
			try
			{
				int num = int.Parse(input);
				if (num <= 0)
				{
					return false;
				}
			}
			catch
			{
				return false;
			}

			return true;
		}

		private bool ValidateFloatInput(string input)
		{
			try
			{
				float num = float.Parse(input);
				if (num <= 0)
				{
					return false;
				}
			}
			catch
			{
				return false;
			}

			return true;
		}

		public bool AllParametersAreValid()
		{
			return (
				    (textBoxNumOfTeeth.ForeColor != System.Drawing.Color.Red)
				    &&
				    (textBoxHeight.ForeColor != System.Drawing.Color.Red)
                    &&
                    (textBoxWidth.ForeColor != System.Drawing.Color.Red)
				    &&
				    (textBoxExtentsEdit.ForeColor != System.Drawing.Color.Red)
				   );
		}
	}
}