namespace Tarea1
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
            txt_agregar_tarea = new TextBox();
            btn_agregar_tarea = new Button();
            lst_tareas = new ListBox();
            btn_eliminar = new Button();
            SuspendLayout();
            // 
            // txt_agregar_tarea
            // 
            txt_agregar_tarea.Location = new Point(39, 36);
            txt_agregar_tarea.Name = "txt_agregar_tarea";
            txt_agregar_tarea.Size = new Size(404, 39);
            txt_agregar_tarea.TabIndex = 0;
            // 
            // btn_agregar_tarea
            // 
            btn_agregar_tarea.Location = new Point(152, 81);
            btn_agregar_tarea.Name = "btn_agregar_tarea";
            btn_agregar_tarea.Size = new Size(169, 47);
            btn_agregar_tarea.TabIndex = 1;
            btn_agregar_tarea.Text = "Agregar Tarea";
            btn_agregar_tarea.UseVisualStyleBackColor = true;
            // 
            // lst_tareas
            // 
            lst_tareas.FormattingEnabled = true;
            lst_tareas.ItemHeight = 31;
            lst_tareas.Location = new Point(39, 134);
            lst_tareas.Name = "lst_tareas";
            lst_tareas.Size = new Size(404, 221);
            lst_tareas.TabIndex = 2;
            // 
            // btn_eliminar
            // 
            btn_eliminar.Location = new Point(176, 361);
            btn_eliminar.Name = "btn_eliminar";
            btn_eliminar.Size = new Size(118, 47);
            btn_eliminar.TabIndex = 3;
            btn_eliminar.Text = "Eliminar";
            btn_eliminar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(485, 420);
            Controls.Add(btn_eliminar);
            Controls.Add(lst_tareas);
            Controls.Add(btn_agregar_tarea);
            Controls.Add(txt_agregar_tarea);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5, 5, 5, 5);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_agregar_tarea;
        private Button btn_agregar_tarea;
        private ListBox lst_tareas;
        private Button btn_eliminar;
    }
}
