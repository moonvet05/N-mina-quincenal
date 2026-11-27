namespace Nómina_quincenal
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
            label5 = new Label();
            cmbCargo = new ComboBox();
            label6 = new Label();
            textHoras = new TextBox();
            chkTransporte = new CheckBox();
            btnRegistrar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textEmpleado = new TextBox();
            rdbFijo = new RadioButton();
            rdbTemporal = new RadioButton();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            listBox1 = new ListBox();
            groupBox3 = new GroupBox();
            label4 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            lblEmpleado = new Label();
            lblBruto = new Label();
            lblDeducciones = new Label();
            lblNeto = new Label();
            groupBox4 = new GroupBox();
            btnSalir = new Button();
            btnLimpiar = new Button();
            btnResumen = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(2, 77);
            label5.Name = "label5";
            label5.Size = new Size(64, 25);
            label5.TabIndex = 7;
            label5.Text = "Cargo:";
            // 
            // cmbCargo
            // 
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Items.AddRange(new object[] { "Auxiliar", "Técnico", "Supervisor", "Gerente" });
            cmbCargo.Location = new Point(72, 77);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(182, 33);
            cmbCargo.TabIndex = 8;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(46, 130);
            label6.Name = "label6";
            label6.Size = new Size(264, 25);
            label6.TabIndex = 9;
            label6.Text = "Horas trabajadas en la quincena";
            // 
            // textHoras
            // 
            textHoras.Location = new Point(2, 177);
            textHoras.Name = "textHoras";
            textHoras.Size = new Size(220, 31);
            textHoras.TabIndex = 10;
            // 
            // chkTransporte
            // 
            chkTransporte.AutoSize = true;
            chkTransporte.Location = new Point(33, 228);
            chkTransporte.Name = "chkTransporte";
            chkTransporte.Size = new Size(277, 29);
            chkTransporte.TabIndex = 11;
            chkTransporte.Text = "Resibe incentivo de transporte";
            chkTransporte.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(33, 282);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(312, 34);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar empleados";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 25);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 47);
            label2.Name = "label2";
            label2.Size = new Size(82, 25);
            label2.TabIndex = 1;
            label2.Text = "Nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(9, 102);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 2;
            label3.Text = "Contrato:";
            // 
            // textEmpleado
            // 
            textEmpleado.Location = new Point(97, 47);
            textEmpleado.Name = "textEmpleado";
            textEmpleado.Size = new Size(220, 31);
            textEmpleado.TabIndex = 3;
            // 
            // rdbFijo
            // 
            rdbFijo.AutoSize = true;
            rdbFijo.Location = new Point(108, 102);
            rdbFijo.Name = "rdbFijo";
            rdbFijo.Size = new Size(65, 29);
            rdbFijo.TabIndex = 4;
            rdbFijo.TabStop = true;
            rdbFijo.Text = "Fijo";
            rdbFijo.UseVisualStyleBackColor = true;
            // 
            // rdbTemporal
            // 
            rdbTemporal.AutoSize = true;
            rdbTemporal.Location = new Point(197, 100);
            rdbTemporal.Name = "rdbTemporal";
            rdbTemporal.Size = new Size(110, 29);
            rdbTemporal.TabIndex = 5;
            rdbTemporal.TabStop = true;
            rdbTemporal.Text = "Temporal";
            rdbTemporal.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdbTemporal);
            groupBox1.Controls.Add(rdbFijo);
            groupBox1.Controls.Add(textEmpleado);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(39, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(438, 184);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos del empleado";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnRegistrar);
            groupBox2.Controls.Add(chkTransporte);
            groupBox2.Controls.Add(textHoras);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(cmbCargo);
            groupBox2.Controls.Add(label5);
            groupBox2.Location = new Point(42, 216);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(439, 325);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "Registros de pago";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(49, 30);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(379, 204);
            listBox1.TabIndex = 15;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(listBox1);
            groupBox3.Location = new Point(597, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(471, 256);
            groupBox3.TabIndex = 16;
            groupBox3.TabStop = false;
            groupBox3.Text = "Nomina registrada";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 31);
            label4.Name = "label4";
            label4.Size = new Size(203, 25);
            label4.TabIndex = 17;
            label4.Text = "Empleados registrados: ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(53, 147);
            label7.Name = "label7";
            label7.Size = new Size(157, 25);
            label7.TabIndex = 18;
            label7.Text = "Total deducciones:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(53, 86);
            label8.Name = "label8";
            label8.Size = new Size(102, 25);
            label8.TabIndex = 19;
            label8.Text = "Total bruto:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(53, 205);
            label9.Name = "label9";
            label9.Size = new Size(94, 25);
            label9.TabIndex = 20;
            label9.Text = "Total neto:";
            // 
            // lblEmpleado
            // 
            lblEmpleado.AutoSize = true;
            lblEmpleado.Location = new Point(294, 31);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(69, 25);
            lblEmpleado.TabIndex = 21;
            lblEmpleado.Text = "label10";
            // 
            // lblBruto
            // 
            lblBruto.AutoSize = true;
            lblBruto.Location = new Point(294, 86);
            lblBruto.Name = "lblBruto";
            lblBruto.Size = new Size(69, 25);
            lblBruto.TabIndex = 22;
            lblBruto.Text = "label11";
            // 
            // lblDeducciones
            // 
            lblDeducciones.AutoSize = true;
            lblDeducciones.Location = new Point(294, 147);
            lblDeducciones.Name = "lblDeducciones";
            lblDeducciones.Size = new Size(69, 25);
            lblDeducciones.TabIndex = 23;
            lblDeducciones.Text = "label12";
            // 
            // lblNeto
            // 
            lblNeto.AutoSize = true;
            lblNeto.Location = new Point(294, 205);
            lblNeto.Name = "lblNeto";
            lblNeto.Size = new Size(69, 25);
            lblNeto.TabIndex = 24;
            lblNeto.Text = "label13";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(lblNeto);
            groupBox4.Controls.Add(lblDeducciones);
            groupBox4.Controls.Add(lblBruto);
            groupBox4.Controls.Add(lblEmpleado);
            groupBox4.Controls.Add(label9);
            groupBox4.Controls.Add(label8);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(label4);
            groupBox4.Location = new Point(593, 283);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(483, 263);
            groupBox4.TabIndex = 25;
            groupBox4.TabStop = false;
            groupBox4.Text = "Resumen";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(852, 552);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(224, 42);
            btnSalir.TabIndex = 26;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(419, 552);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(224, 42);
            btnLimpiar.TabIndex = 27;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnResumen
            // 
            btnResumen.Location = new Point(39, 552);
            btnResumen.Name = "btnResumen";
            btnResumen.Size = new Size(224, 42);
            btnResumen.TabIndex = 28;
            btnResumen.Text = "Mostrar resumen";
            btnResumen.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1151, 638);
            Controls.Add(btnResumen);
            Controls.Add(btnLimpiar);
            Controls.Add(btnSalir);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Nomina Quincenal";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label5;
        private ComboBox cmbCargo;
        private Label label6;
        private TextBox textHoras;
        private CheckBox chkTransporte;
        private Button btnRegistrar;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textEmpleado;
        private RadioButton rdbFijo;
        private RadioButton rdbTemporal;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ListBox listBox1;
        private GroupBox groupBox3;
        private Label label4;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lblEmpleado;
        private Label lblBruto;
        private Label lblDeducciones;
        private Label lblNeto;
        private GroupBox groupBox4;
        private Button btnSalir;
        private Button btnLimpiar;
        private Button btnResumen;
    }
}
