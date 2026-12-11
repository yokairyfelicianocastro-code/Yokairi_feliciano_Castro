namespace Control_de_inventario_examen_final
{
    public partial class Form1 : Form
    {
        
        private Label lblTitulo, lblResultado, lblHistorial;
        private TextBox txtCodigo, txtProducto, txtCosto, txtExistencia, txtMinimo, txtMovimiento;
        private RadioButton rbtEntrada, rbtSalida;
        private Button btnRegistrar, btnAplicar, btnNuevo, btnSalir;
        private ListBox lstHistorial;
        private ErrorProvider errorProvider;

        
        private Producto producto = null;                              // producto registrado
        private List<Movimiento> historial = new List<Movimiento>();   // historial de movimientos
        private readonly System.Globalization.CultureInfo formato = System.Globalization.CultureInfo.InvariantCulture; // formato 4,800.00

        public Form1()
        {
            InitializeComponent();
            CrearInterfaz();
            MostrarResultado();
        }

        
        private void CrearInterfaz()
        {
            Text = "Almacén La Económica - Inventario (frmInventario)";
            ClientSize = new Size(650, 390);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            errorProvider = new ErrorProvider();
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;

            lblTitulo = new Label();
            lblTitulo.Text = "Almacén La Económica - Inventario (frmInventario)";
            lblTitulo.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblTitulo.Location = new Point(15, 12);
            lblTitulo.AutoSize = true;
            Controls.Add(lblTitulo);

            //  Código y Producto
            CrearLabel("Código:", 15, 50);
            txtCodigo = CrearTextBox("txtCodigo", 100, 47, 110);
            txtCodigo.MaxLength = 3;
            CrearLabel("Producto:", 235, 50);
            txtProducto = CrearTextBox("txtProducto", 315, 47, 300);

            //  Costo, Existencia y Mínimo
            CrearLabel("Costo:", 15, 88);
            txtCosto = CrearTextBox("txtCosto", 100, 85, 110);
            CrearLabel("Existencia:", 235, 88);
            txtExistencia = CrearTextBox("txtExistencia", 315, 85, 100);
            CrearLabel("Mínimo:", 445, 88);
            txtMinimo = CrearTextBox("txtMinimo", 515, 85, 100);

            //  Movimiento y tipo
            CrearLabel("Movimiento:", 15, 126);
            txtMovimiento = CrearTextBox("txtMovimiento", 100, 123, 90);

            rbtEntrada = new RadioButton();
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Text = "Entrada";
            rbtEntrada.Location = new Point(235, 124);
            rbtEntrada.AutoSize = true;
            rbtEntrada.Checked = true;
            Controls.Add(rbtEntrada);

            rbtSalida = new RadioButton();
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Text = "Salida";
            rbtSalida.Location = new Point(325, 124);
            rbtSalida.AutoSize = true;
            Controls.Add(rbtSalida);

            
            lblResultado = new Label();
            lblResultado.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblResultado.Location = new Point(15, 165);
            lblResultado.Size = new Size(610, 24);
            Controls.Add(lblResultado);

           
            btnRegistrar = CrearBoton("Registrar", 15, 200, 110);
            btnAplicar = CrearBoton("Aplicar", 135, 200, 110);
            btnNuevo = CrearBoton("Nuevo producto", 255, 200, 140);
            btnSalir = CrearBoton("Salir", 515, 200, 110);

            btnRegistrar.Click += btnRegistrar_Click;
            btnAplicar.Click += btnAplicar_Click;
            btnNuevo.Click += btnNuevo_Click;
            btnSalir.Click += btnSalir_Click;

            
            lblHistorial = new Label();
            lblHistorial.Location = new Point(15, 248);
            lblHistorial.Size = new Size(610, 20);
            Controls.Add(lblHistorial);

            lstHistorial = new ListBox();
            lstHistorial.Location = new Point(15, 270);
            lstHistorial.Size = new Size(610, 105);
            lstHistorial.Font = new Font("Consolas", 9.5f);
            Controls.Add(lstHistorial);

            AcceptButton = btnRegistrar;
        }

        private Label CrearLabel(string texto, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            Controls.Add(lbl);
            return lbl;
        }

        private TextBox CrearTextBox(string nombre, int x, int y, int ancho)
        {
            TextBox txt = new TextBox();
            txt.Name = nombre;
            txt.Location = new Point(x, y);
            txt.Width = ancho;
            Controls.Add(txt);
            return txt;
        }

        private Button CrearBoton(string texto, int x, int y, int ancho)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Location = new Point(x, y);
            btn.Size = new Size(ancho, 34);
            Controls.Add(btn);
            return btn;
        }

        // ErrorProvider
        private bool ValidarProducto()
        {
            bool valido = true;
            errorProvider.Clear();

            if (!EsCodigoValido(txtCodigo.Text.Trim()))
            {
                errorProvider.SetError(txtCodigo, "El código debe tener exactamente 3 dígitos.");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider.SetError(txtProducto, "El nombre del producto no puede estar vacío.");
                valido = false;
            }

            decimal costo;
            if (!decimal.TryParse(txtCosto.Text.Trim(), out costo) || costo <= 0)
            {
                errorProvider.SetError(txtCosto, "El costo debe ser un número decimal mayor que 0.");
                valido = false;
            }

            int existencia;
            if (!int.TryParse(txtExistencia.Text.Trim(), out existencia) || existencia < 0)
            {
                errorProvider.SetError(txtExistencia, "La existencia debe ser un entero de 0 en adelante.");
                valido = false;
            }

            int minimo;
            if (!int.TryParse(txtMinimo.Text.Trim(), out minimo) || minimo <= 0)
            {
                errorProvider.SetError(txtMinimo, "El mínimo debe ser un entero mayor que 0.");
                valido = false;
            }

            return valido;
        }

        private bool EsCodigoValido(string codigo)
        {
            if (codigo.Length != 3)
                return false;

            foreach (char c in codigo)
            {
                if (c < '0' || c > '9')
                    return false;
            }
            return true;
        }

        

        // REGISTRAR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (producto != null)
            {
                MessageBox.Show("Ya hay un producto registrado. Presione \"Nuevo producto\" para registrar otro.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarProducto())
            {
                MessageBox.Show("Hay campos inválidos. Revise los campos marcados con el ícono de error.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string codigo = txtCodigo.Text.Trim();
            string nombre = txtProducto.Text.Trim();
            decimal costo = decimal.Parse(txtCosto.Text.Trim());
            int existencia = int.Parse(txtExistencia.Text.Trim());
            int minimo = int.Parse(txtMinimo.Text.Trim());

            producto = new Producto(codigo, nombre, costo, existencia, minimo);

            historial.Clear();
            ActualizarHistorial();
            BloquearCampos(true);
            MostrarResultado();

            MessageBox.Show("Producto registrado correctamente:\n" + producto.Descripcion() +
                "\nValor del inventario: RD$ " + producto.ValorInventario.ToString("N2", formato),
                "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            VerificarReposicion();
            txtMovimiento.Focus();
        }

        // APLICAR
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            if (producto == null)
            {
                MessageBox.Show("Debe registrar un producto antes de aplicar un movimiento.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            errorProvider.SetError(txtMovimiento, "");

            int cantidad;
            if (!int.TryParse(txtMovimiento.Text.Trim(), out cantidad) || cantidad <= 0)
            {
                errorProvider.SetError(txtMovimiento, "El movimiento debe ser un entero mayor que 0.");
                MessageBox.Show("Hay campos inválidos. El movimiento debe ser un entero mayor que 0.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TipoMovimiento tipo = rbtEntrada.Checked ? TipoMovimiento.Entrada : TipoMovimiento.Salida;

            if (tipo == TipoMovimiento.Salida && cantidad > producto.Existencia)
            {
                errorProvider.SetError(txtMovimiento,
                    "La salida supera la existencia actual (" + producto.Existencia + ").");
                MessageBox.Show("Hay campos inválidos. La salida de " + cantidad +
                    " supera la existencia actual de " + producto.Existencia + ".",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tipo == TipoMovimiento.Salida)
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Confirma la salida de " + cantidad + " unidades de " + producto.Nombre + "?",
                    "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.No)
                    return;
            }

            try
            {
                producto.AplicarMovimiento(tipo, cantidad);

                Movimiento mov = new Movimiento();
                mov.Tipo = tipo;
                mov.Cantidad = cantidad;
                mov.ExistenciaResultante = producto.Existencia;
                mov.Fecha = DateTime.Now;
                historial.Add(mov);

                txtMovimiento.Clear();

                MessageBox.Show("Movimiento aplicado: " + tipo + " de " + cantidad + " unidades.\n" +
                    "Existencia actual: " + producto.Existencia + "\n" +
                    "Valor del inventario: RD$ " + producto.ValorInventario.ToString("N2", formato),
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                VerificarReposicion();
            }
            catch (InvalidOperationException ex)
            {
                errorProvider.SetError(txtMovimiento, ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                errorProvider.SetError(txtMovimiento, ex.Message);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                MostrarResultado();
                ActualizarHistorial();
            }
        }

        // NUEVO PRODUCTO
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            rbtEntrada.Checked = true;

            errorProvider.Clear();
            producto = null;
            historial.Clear();

            BloquearCampos(false);
            MostrarResultado();
            ActualizarHistorial();
            txtCodigo.Focus();
        }

        // SALIR
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?",
                "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
                Close();
        }

        // ================= MÉTODOS DE APOYO =================
        private void BloquearCampos(bool bloquear)
        {
            txtCodigo.ReadOnly = bloquear;
            txtProducto.ReadOnly = bloquear;
            txtCosto.ReadOnly = bloquear;
            txtExistencia.ReadOnly = bloquear;
            txtMinimo.ReadOnly = bloquear;
        }

        private void MostrarResultado()
        {
            if (producto == null)
            {
                lblResultado.Text = "Existencia actual: -     Valor del inventario: RD$ 0.00";
                lblResultado.ForeColor = SystemColors.ControlText;
            }
            else
            {
                lblResultado.Text = "Existencia actual: " + producto.Existencia +
                    "     Valor del inventario: RD$ " + producto.ValorInventario.ToString("N2", formato);

                if (producto.NecesitaReponer)
                    lblResultado.ForeColor = Color.Firebrick;
                else
                    lblResultado.ForeColor = Color.DarkGreen;
            }
        }

        private void VerificarReposicion()
        {
            if (producto != null && producto.NecesitaReponer)
            {
                MessageBox.Show("¡Producto por reponer!\n" + producto.Descripcion() +
                    "\nExistencia actual (" + producto.Existencia + ") es menor o igual al mínimo (" +
                    producto.Minimo + ").",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarHistorial()
        {
            lstHistorial.Items.Clear();
            foreach (Movimiento m in historial)
                lstHistorial.Items.Add(m);

            int totalEntradas = historial.Where(m => m.Tipo == TipoMovimiento.Entrada).Sum(m => m.Cantidad);
            int totalSalidas = historial.Where(m => m.Tipo == TipoMovimiento.Salida).Sum(m => m.Cantidad);

            lblHistorial.Text = "Historial de movimientos: " + historial.Count +
                "   |   Total entradas: " + totalEntradas + "   |   Total salidas: " + totalSalidas;
        }
    }

    

    public enum TipoMovimiento
    {
        Entrada,
        Salida
    }

    // Clase base (HERENCIA)
    public abstract class Articulo
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        protected Articulo(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
        }

        public abstract string Descripcion();
    }

    // Producto hereda de Articulo
    public class Producto : Articulo
    {
        public decimal Costo { get; private set; }
        public int Existencia { get; private set; }
        public int Minimo { get; private set; }

        public Producto(string codigo, string nombre, decimal costo, int existencia, int minimo)
            : base(codigo, nombre)
        {
            Costo = costo;
            Existencia = existencia;
            Minimo = minimo;
        }

        // Valor del inventario = existencia x costo
        public decimal ValorInventario
        {
            get { return Existencia * Costo; }
        }

        // Se repone cuando la existencia es menor o igual al mínimo
        public bool NecesitaReponer
        {
            get { return Existencia <= Minimo; }
        }

        public void AplicarMovimiento(TipoMovimiento tipo, int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que 0.");

            switch (tipo)
            {
                case TipoMovimiento.Entrada:
                    Existencia += cantidad;
                    break;

                case TipoMovimiento.Salida:
                    if (cantidad > Existencia)
                        throw new InvalidOperationException(
                            "La salida (" + cantidad + ") supera la existencia actual (" + Existencia + ").");
                    Existencia -= cantidad;
                    break;
            }
        }

        public override string Descripcion()
        {
            return Codigo + " - " + Nombre;
        }
    }

    public class Movimiento
    {
        public TipoMovimiento Tipo { get; set; }
        public int Cantidad { get; set; }
        public int ExistenciaResultante { get; set; }
        public DateTime Fecha { get; set; }

        public override string ToString()
        {
            return Fecha.ToString("HH:mm:ss") + "   " + Tipo.ToString().PadRight(8) +
                   Cantidad.ToString().PadLeft(5) + "   ->  Existencia: " + ExistenciaResultante;
        }
    }
}
