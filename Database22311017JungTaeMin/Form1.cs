using MySql.Data.MySqlClient;
using System.Data;

namespace Database22311017JungTaeMin
{
    public partial class Form1 : Form
    {
        private const int PreviewRowLimit = 1000;
        private string? _connectionString;
        /// <summary>
        /// 폼 생성자. 디자이너가 만든 컨트롤을 초기화한다.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// [연결] 버튼 클릭 처리.
        /// 입력값으로 연결 문자열을 만들고 실제로 Open이 되는지 확인한다.
        /// 성공하면 연결 문자열을 저장하고 테이블 목록을 불러온다.
        /// </summary>
        private void btnConnect_Click(object? sender, EventArgs e)
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = txtServer.Text.Trim(),
                Port = uint.TryParse(txtPort.Text, out var port) ? port : 3306,
                UserID = txtUser.Text.Trim(),
                Password = txtPassword.Text,
                Database = txtDatabase.Text.Trim(),
            };

            try
            {
                using var conn = new MySqlConnection(builder.ConnectionString);
                conn.Open();
                _connectionString = builder.ConnectionString;
                LoadTables(conn);
                lblStatus.Text = $"연결됨: {builder.Server}/{builder.Database}";
            }
            catch (MySqlException ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// 열린 연결로 SHOW TABLES를 실행하고
        /// 결과 테이블 이름을 왼쪽 ListBox에 채운다.
        /// </summary>
        private void LoadTables(MySqlConnection conn)
        {
            lstTables.Items.Clear();
            using var cmd = new MySqlCommand("SHOW TABLES", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lstTables.Items.Add(reader.GetString(0));
            }
        }

        /// <summary>
        /// 테이블 목록에서 항목을 선택하면
        /// 해당 테이블의 SELECT 쿼리를 만들어 입력창에 표시하고 바로 실행한다.
        /// </summary>
        private void lstTables_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstTables.SelectedItem is not string table) return;

            string sql = $"SELECT * FROM {QuoteIdentifier(table)} LIMIT {PreviewRowLimit}";
            txtQuery.Text = sql;
            ShowQueryResult(sql);
        }

        /// <summary>
        /// [실행] 버튼 클릭 처리. 입력창의 SQL을 그대로 실행한다.
        /// </summary>
        private void btnRun_Click(object? sender, EventArgs e)
        {
            ShowQueryResult(txtQuery.Text);
        }

        /// <summary>
        /// SQL을 실행해 결과를 DataTable에 담고 DataGridView에 바인딩한다.
        /// MySqlDataAdapter.Fill이 연결 Open/Close를 알아서 처리한다.
        /// </summary>
        private void ShowQueryResult(string sql)
        {
            if (_connectionString is null)
            {
                MessageBox.Show("먼저 DB에 연결하세요.");
                return;
            }
            if (string.IsNullOrWhiteSpace(sql)) return;

            try
            {
                using var conn = new MySqlConnection(_connectionString);
                using var adapter = new MySqlDataAdapter(sql, conn);
                var table = new DataTable();
                adapter.Fill(table);
                dgvResult.DataSource = table;
                lblStatus.Text = $"{table.Rows.Count}행 조회";
            }
            catch (MySqlException ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// MySQL 식별자(테이블명 등)를 백틱으로 감싸고
        /// 내부 백틱을 이스케이프해 SQL 인젝션을 막는다.
        /// </summary>
        private static string QuoteIdentifier(string name)
        {
            return "`" + name.Replace("`", "``") + "`";
        }

        /// <summary>
        /// DB 예외를 사용자에게 메시지 박스로 보여준다.
        /// </summary>
        private static void ShowError(MySqlException ex)
        {
            MessageBox.Show($"[{ex.Number}] {ex.Message}", "DB 오류",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
