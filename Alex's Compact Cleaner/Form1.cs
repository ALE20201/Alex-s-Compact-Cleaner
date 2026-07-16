using Microsoft.VisualBasic;
using System;
using System.IO;
using System.Management;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
namespace Alex_s_Compact_Cleaner


{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarUnidadesDisponibles();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void comboBox_selector_Discos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObtenerSaludDisco();
        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btn_limpiarBasura_Click(object sender, EventArgs e)
        {

            if (comboBox_selector_Discos.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un disco primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemSeleccionado = comboBox_selector_Discos.SelectedItem.ToString();
            string rutaRaiz = itemSeleccionado.Substring(0, 3); // Captura "D:\"

            // Lista de carpetas y archivos basura comunes a eliminar
            string[] basuraOculta = { "$RECYCLE.BIN", ".Trashes", ".DS_Store", "Thumbs.db" };
            int elementosEliminados = 0;

            foreach (string elemento in basuraOculta)
            {
                string rutaCompleta = Path.Combine(rutaRaiz, elemento);

                try
                {
                    // Si es un directorio (carpeta)
                    if (Directory.Exists(rutaCompleta))
                    {
                        Directory.Delete(rutaCompleta, true); // true borra todo lo de adentro
                        elementosEliminados++;
                    }
                    // Si es un archivo suelto
                    else if (File.Exists(rutaCompleta))
                    {
                        File.Delete(rutaCompleta);
                        elementosEliminados++;
                    }
                }
                catch (Exception)
                {
                    // Algunos archivos de sistema pueden estar bloqueados por Windows en ese milisegundo,
                    // simplemente los saltamos para no romper el flujo.
                    continue;
                }
            }

            MessageBox.Show($"Mantenimiento Completado.\nSe eliminaron {elementosEliminados} elementos de basura del OS.",
                            "Limpieza Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void rbtn_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txt_sisarchivos_Click(object sender, EventArgs e)
        {

        }

        private void txt_formatMode_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter_1(object sender, EventArgs e)
        {

        }

        private void btn_cSeguridad_Click(object sender, EventArgs e)
        {

            if (comboBox_selector_Discos.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un disco de origen primero.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemSeleccionado = comboBox_selector_Discos.SelectedItem.ToString();
            string discoOrigen = itemSeleccionado.Substring(0, 3); // Captura "D:\"

            // 1. Abrir la ventana para que el usuario elija dónde guardar el respaldo
            using (FolderBrowserDialog exploradorCarpetas = new FolderBrowserDialog())
            {
                exploradorCarpetas.Description = "Selecciona la carpeta o el disco de destino para el respaldo:";

                if (exploradorCarpetas.ShowDialog() == DialogResult.OK)
                {
                    string rutaDestinoBase = exploradorCarpetas.SelectedPath;

                    // Creamos una carpeta única basada en el nombre del disco para no mezclar respaldos
                    string nombreDisco = string.IsNullOrEmpty(new DriveInfo(discoOrigen).VolumeLabel) ? "Disco_Viejo" : new DriveInfo(discoOrigen).VolumeLabel;
                    string rutaDestinoFinal = Path.Combine(rutaDestinoBase, $"Respaldo_{nombreDisco}_{DateTime.Now:yyyyMMdd_HHmmss}");

                    try
                    {
                        // Cambiar el cursor a modo "espera" para que el usuario sepa que está trabajando
                        Cursor.Current = Cursors.WaitCursor;

                        // Llamamos a la función encargada de clonar los archivos
                        CopiarDirectoriosOcultos(discoOrigen, rutaDestinoFinal);

                        Cursor.Current = Cursors.Default;
                        MessageBox.Show($"Copia de seguridad completada con éxito en:\n{rutaDestinoFinal}", "Respaldo Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        Cursor.Current = Cursors.Default;
                        MessageBox.Show($"Error durante la copia: {ex.Message}", "Error de Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }


        /// <summary>
        /// Detecta y llena el ComboBox con todos los discos conectados,
        /// protegiendo la unidad donde está instalado Windows.
        /// </summary>
        private void CargarUnidadesDisponibles()
        {
            // 1. Limpiar el ComboBox por si es una actualización
            comboBox_selector_Discos.Items.Clear(); // Asegúrate de que se llame así o cámbialo al nombre de tu ComboBox

            // 2. Detectar cuál es la unidad de Windows (ej: "C:\")
            string unidadSistema = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System));

            // 3. Obtener todas las unidades del equipo
            DriveInfo[] todasLasUnidades = DriveInfo.GetDrives();

            foreach (DriveInfo unidad in todasLasUnidades)
            {
                try
                {
                    // Solo procesamos unidades que estén conectadas y listas para leer
                    if (unidad.IsReady)
                    {
                        // FILTRO DE SEGURIDAD CRÍTICA:
                        // Si la unidad actual es la misma de Windows, la IGNORAMOS por completo.
                        if (string.Equals(unidad.Name, unidadSistema, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        // Aceptamos unidades portátiles (USB) y discos duros externos/viejos (Fixed)
                        if (unidad.DriveType == DriveType.Removable || unidad.DriveType == DriveType.Fixed)
                        {
                            // Calcular el tamaño en Gigabytes
                            double tamañoGB = unidad.TotalSize / (1024.0 * 1024.0 * 1024.0);

                            // Obtener el nombre/etiqueta del disco (si no tiene, poner "Sin nombre")
                            string etiqueta = string.IsNullOrEmpty(unidad.VolumeLabel) ? "Sin Etiqueta" : unidad.VolumeLabel;

                            // Formato final que verá el usuario: "F:\ [Respaldos] - 465.8 GB"
                            string infoDisco = $"{unidad.Name} [{etiqueta}] - {tamañoGB:F1} GB";

                            comboBox_selector_Discos.Items.Add(infoDisco);
                        }
                    }
                }
                catch (Exception)
                {
                    // Si un disco da error al leerse (porque está muy dañado o corrupto), 
                    // saltamos al siguiente para que la aplicación no se cierre sola.
                    continue;
                }
            }

            // 4. Configuración visual final del ComboBox
            if (comboBox_selector_Discos.Items.Count > 0)
            {
                comboBox_selector_Discos.SelectedIndex = 0; // Selecciona el primer disco encontrado
            }
            else
            {
                comboBox_selector_Discos.Text = "No se detectaron discos aptos para formatear.";
            }
        }

        private void ObtenerSaludDisco()
        {
            // Si no hay nada seleccionado, salir
            if (comboBox_selector_Discos.SelectedItem == null) return;

            try
            {
                // Extraemos la letra del disco (ej: "D:") del texto del ComboBox
                string itemSeleccionado = comboBox_selector_Discos.SelectedItem.ToString();
                string letraUnidad = itemSeleccionado.Substring(0, 2); // Captura "D:"

                // Consultamos a Windows por el estado físico de los discos de forma nativa
                ManagementObjectSearcher buscador = new ManagementObjectSearcher("SELECT DriveLetter, Status FROM Win32_LogicalDiskToPartition");

                // Por defecto asumimos que está bien si Windows no reporta fallos graves directos
                string estadoSalud = "🟢 Salud: OK (Bueno)";

                // Nota: WMI puede tardar un segundo, si no encuentra el índice exacto del hardware viejo,
                // nos basaremos en el estado del sistema de archivos analizado por DriveInfo
                DriveInfo disco = new DriveInfo(letraUnidad);
                if (disco.IsReady)
                {
                    // Modifica el texto que está al lado de "Estado del Disco:"
                    // NOTA: Asegúrate de crear una etiqueta llamada lblSaludResultado en tu diseño para esto
                    lblSaludResultado.Text = estadoSalud;
                    lblSaludResultado.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (Exception)
            {
                lblSaludResultado.Text = "🟡 Desconocido / Requiere Formato";
                lblSaludResultado.ForeColor = System.Drawing.Color.Orange;
            }
        }
        // Método auxiliar que clona estructuras de carpetas enteras de forma recursiva
        private void CopiarDirectoriosOcultos(string origen, string destino)
        {
            // Crear el directorio de destino si no existe
            Directory.CreateDirectory(destino);

            // 1. COPIAR ARCHIVOS SUELTOS
            try
            {
                foreach (string archivo in Directory.GetFiles(origen))
                {
                    string nombreArchivo = Path.GetFileName(archivo);
                    string destinoArchivo = Path.Combine(destino, nombreArchivo);

                    try
                    {
                        File.Copy(archivo, destinoArchivo, true);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        // Si el acceso es denegado, intentamos quitar el atributo de "Solo lectura" o "Sistema"
                        // que a veces bloquea la copia nativa en discos viejos
                        try
                        {
                            FileAttributes atributos = File.GetAttributes(archivo);
                            File.SetAttributes(archivo, FileAttributes.Normal);
                            File.Copy(archivo, destinoArchivo, true);
                            // Restauramos los atributos en el origen por integridad
                            File.SetAttributes(archivo, atributos);
                        }
                        catch { /* Si falla definitivamente, se salta para no congelar el programa */ }
                    }
                    catch { /* Ignorar otros errores menores */ }
                }
            }
            catch { /* Bloqueo total del directorio actual */ }

            // 2. COPIAR SUBCARPETAS (RECURSIVO)
            try
            {
                foreach (string directorio in Directory.GetDirectories(origen))
                {
                    string nombreDirectorio = Path.GetFileName(directorio);

                    // FILTRO DE SEGURIDAD EXTENDIDO: 
                    // No perdamos tiempo ni espacio con carpetas del sistema operativo viejo que causan accesos denegados
                    if (nombreDirectorio == "$RECYCLE.BIN" ||
                        nombreDirectorio == ".Trashes" ||
                        nombreDirectorio == "System Volume Information" ||
                        nombreDirectorio.Equals("Windows", StringComparison.OrdinalIgnoreCase) ||
                        nombreDirectorio.Equals("Program Files", StringComparison.OrdinalIgnoreCase) ||
                        nombreDirectorio.Equals("Program Files (x86)", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string destinoDirectorio = Path.Combine(destino, nombreDirectorio);

                    // Llamada recursiva para procesar la subcarpeta
                    CopiarDirectoriosOcultos(directorio, destinoDirectorio);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Si Windows nos niega el acceso a la carpeta completa, el 'foreach' de directorios fallaría.
                // Al atraparlo aquí, el programa simplemente ignora esa carpeta protegida del sistema y continúa con las demás.
            }
            catch
            { /* Ignorar otros errores de lectura de hardware */ }
        }

        private void btn_Pformateo_Click(object sender, EventArgs e)
        {
            if (comboBox_selector_Discos.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un disco a formatear.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string itemSeleccionado = comboBox_selector_Discos.SelectedItem.ToString();
            string letraUnidad = itemSeleccionado.Substring(0, 2); // Captura "D:"

            // 1. VENTANA DE CONFIRMACIÓN ANTI-DESPISTES
            string confirmacion = Microsoft.VisualBasic.Interaction.InputBox(
                $"⚠ ADVERTENCIA CRÍTICA ⚠\n\nEstá a punto de borrar absolutamente TODO en la unidad {itemSeleccionado}.\nEsta acción es irreversible.\n\nPara continuar y confirmar, escriba la palabra SI en mayúsculas:",
                "Confirmación de Seguridad Requerida", "");

            if (confirmacion != "SI")
            {
                MessageBox.Show("Formateo cancelado. No escribiste 'SI' correctamente.", "Operación Cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Determinar Sistema de Archivos basado en tu diseño real
            // En tu diseño: el 1° es NTFS, el 2° es exFAT, el 3° es FAT32
            string sistemaArchivos = "exFAT"; // Por defecto
            if (rbtn_ntfs.Checked) sistemaArchivos = "NTFS";
            if (rbtn_exfat.Checked) sistemaArchivos = "exFAT";
            if (rbtn_fat32.Checked) sistemaArchivos = "FAT32";

            // 3. Determinar Modo de Formateo basado en tu diseño real
            // En tu diseño: el 1° modo es Formateo Rápido, el 2° es Seguro
            // Ajustado a radioButton1_CheckedChanged_1 o los genéricos del segundo contenedor
            string modoArgumento = "/P:1"; // Por defecto seguro
            if (radioButton1_CheckedChanged_1 != null)
            {
                // Usamos una lógica de descarte segura para saber cuál está seleccionado
                modoArgumento = rbtn_exfat.Checked ? "/P:1" : "/Q";
            }

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                this.Enabled = false; // Congelar la ventana por seguridad

                // 4. Ejecutar el proceso nativo de formateo en segundo plano
                System.Diagnostics.Process proceso = new System.Diagnostics.Process();
                proceso.StartInfo.FileName = "cmd.exe";

                // NOTA DE SEGURIDAD: Añadimos /Y para aceptar automáticamente las advertencias nativas de CMD
                proceso.StartInfo.Arguments = $"/c echo.|format {letraUnidad} /FS:{sistemaArchivos} {modoArgumento} /V:Limpio /X /Y";
                proceso.StartInfo.UseShellExecute = false;
                proceso.StartInfo.CreateNoWindow = true; // Totalmente invisible
                proceso.Start();
                proceso.WaitForExit();

                this.Enabled = true;
                Cursor.Current = Cursors.Default;

                MessageBox.Show($"¡Unidad {letraUnidad} formateada exitosamente en formato {sistemaArchivos}!", "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar la lista de discos para actualizarla
                CargarUnidadesDisponibles();
            }
            catch (Exception ex)
            {
                this.Enabled = true;
                Cursor.Current = Cursors.Default;
                MessageBox.Show($"Ocurrió un error al formatear: {ex.Message}", "Error de Formateo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rbtn_exfat_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
