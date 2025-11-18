using System;
using System.ComponentModel;   // Para Category y Description
using System.Drawing;          // Para Color
using System.Windows.Forms;    // Para TextBox

namespace Personalizar_control_hint
{
    public partial class TextBoxHint : TextBox
    {
        // 1) Campo privado donde guardamos el texto del hint
        private string strHint;

        // 2) Propiedad pública que aparecerá en el diseñador
        [Category("Hint")]
        [Description("Texto de sugerencia que se muestra cuando el TextBox está vacío.")]
        public string Hint
        {
            get { return strHint; }
            set
            {
                strHint = value;

                // Si no hay texto escrito y el Hint NO está vacío,
                // mostramos el hint en gris
                if (string.IsNullOrEmpty(this.Text) && !string.IsNullOrEmpty(Hint))
                {
                    this.Text = Hint;
                    this.ForeColor = Color.Gray;
                }
            }
        }

        // 3) Constructor del control
        public TextBoxHint()
        {
            InitializeComponent();     // ahora es un método vacío, no pasa nada

            // Color por defecto del texto "real" (cuando no es hint)
            this.ForeColor = Color.Black;
        }

        // 4) Cuando el usuario entra en el TextBox (clic / Tab)
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);

            // Si lo que se ve es el hint, lo limpiamos
            if (this.Text == Hint)
            {
                this.Clear();              // borramos el texto
                this.ForeColor = Color.Black; // texto normal
            }
        }

        // 5) Cuando el usuario sale del TextBox
        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);

            // Si se ha quedado vacío y tenemos hint, lo mostramos
            if (string.IsNullOrEmpty(this.Text) && !string.IsNullOrEmpty(Hint))
            {
                this.Text = Hint;
                this.ForeColor = Color.Gray;
            }
        }

        /* 
        pasos:

        2) Crear el archivo del control:
           - En el Explorador de soluciones:
             Botón derecho en el proyecto → Agregar → Nuevo elemento…
             Seleccionar: "Control de usuario (Windows Forms)"
             Nombre: TextBoxHint.cs

        3) Modificar la clase generada:
           - Visual Studio crea el control heredando de UserControl.
           - Cambiarlo para que herede de TextBox:
                public partial class TextBoxHint : TextBox

        4) Limpiar el archivo Designer:
           - Abrir TextBoxHint.Designer.cs
           - Borrar todo su contenido y dejar solo:

                namespace <tu_namespace>
                {
                    partial class TextBoxHint
                    {
                        private void InitializeComponent()
                        {
                            // Este control no necesita diseño visual
                        }
                    }
                }

           - Esto es necesario porque un TextBox no utiliza autoscaling,
             eventos Load ni elementos visuales que crea un UserControl.

        5) Añadir un campo privado para almacenar el hint:
                private string strHint;

        6) Añadir la propiedad pública "Hint":
                [Category("Hint")]
                [Description("Texto de sugerencia que aparece cuando el control está vacío.")]
                public string Hint { ... }

           - Esta propiedad permite configurar el hint desde el diseñador.

        7) Implementar el comportamiento:
           - En el constructor: establecer color y, opcionalmente,
             mostrar el hint al inicio.

           - Sobrescribir OnGotFocus:
                · Si el texto actual es el hint → borrarlo + texto negro.

           - Sobrescribir OnLostFocus:
                · Si el usuario no ha escrito nada → restaurar el hint gris.

        8) Compilar el proyecto:
           - Menú Compilar → Compilar solución.
           - El control aparecerá automáticamente en el Cuadro de herramientas.

        9) Usar el control en el formulario:
           - Abrir Form1 en modo diseño.
           - Desde el Cuadro de herramientas arrastrar "TextBoxHint".
           - En Propiedades → escribir el valor de Hint (ej: "Nombre").


        El TextBoxHint actúa como un TextBox normal, pero mostrando un 
        texto de ayuda cuando está vacío y gestionando el color 
        automáticamente según el foco.
*/
    }
}
