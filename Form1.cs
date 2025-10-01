using System.Data;

namespace CsvGridApp
{
    public partial class Form1 : Form
    {
        private string _logFilePath;

        //Initialization
        public Form1()
        {
            InitializeComponent();

            this.Text = "CSV Grid App";

            //Setup log file path on Desktop
            _logFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "CsvGridApp_Log.txt"
            );

            //Initialize GridView
            var dataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.CellSelect
            };

            dataGridView.CellDoubleClick += OnCellDoubleClick;
            this.Controls.Add(dataGridView);

            //Fill table with data
            try
            {
                string solutionDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent?.Parent?.Parent?.FullName;

                string csvPath = Path.Combine(solutionDir, "data.csv");

                var table = LoadCsvToDataTable(csvPath);
                dataGridView.DataSource = table;
            }
            catch (Exception ex)
            {
                LogError(ex);
                MessageBox.Show("Error loading CSV. Check log file on Desktop.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Called when a cell in the grid view is double clicked
        private void OnCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var dgv = sender as DataGridView;
                    var value = dgv[e.ColumnIndex, e.RowIndex].Value?.ToString();

                    //Open in a new form
                    var detailForm = new Form
                    {
                        Text = "Cell Value [" + e.RowIndex + ", " + e.ColumnIndex + "]"
                    };

                    var label = new Label
                    {
                        Text = value ?? "(null)",
                        TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    };

                    detailForm.Controls.Add(label);
                    detailForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                LogError(ex);
            }
        }

        //Loads data.csv from the debug folder to a datatable
        private DataTable LoadCsvToDataTable(string filePath)
        {
            var dt = new DataTable();

            foreach (var line in File.ReadLines(filePath))
            {
                var values = line.Split(',');
                if (dt.Columns.Count < values.Length)
                {
                    while (dt.Columns.Count < values.Length)
                    {
                        dt.Columns.Add("Col" + (dt.Columns.Count + 1));
                    }
                }

                dt.Rows.Add(values);
            }

            return dt;
        }

        //Called to log errors to desktop log file
        private void LogError(Exception ex)
        {
            try
            {
                File.AppendAllText(_logFilePath,
                    $"{DateTime.Now}: {ex.Message}\n{ex.StackTrace}\n");
            }
            catch
            {
                MessageBox.Show("Failed to create log file on Desktop.", "Logging Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}