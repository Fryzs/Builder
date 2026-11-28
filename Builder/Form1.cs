using Builder.BuilderMonitors;

namespace Builder
{
    public partial class Form1 : Form
    {
        private readonly MonitorDirector director = new MonitorDirector();
        private readonly List<Monitor> clones = new List<Monitor>();
        private Monitor? lastMonitor;

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
        }

        private void ShowMonitor(Monitor monitor, bool isClone = false)
        {
            lastMonitor = monitor;
            var header = isClone ? "КЛОН МОНІТОРА" + Environment.NewLine : "";
            textBox1.Text = header + monitor.ShowInfo();
        }

        /// <summary>Директор збирає монітор заданим будівельником.</summary>
        private void BuildWith(MonitorBuilder builder, string model)
        {
            director.SetBuilder(builder);
            ShowMonitor(director.BuildMonitor(model));
        }

        private void button1_Click(object sender, EventArgs e) =>
            BuildWith(new GamingMonitorBuilder(), "Gaming 27\" QHD 165Hz");

        private void button2_Click(object sender, EventArgs e) =>
            BuildWith(new OfficeMonitorBuilder(), "Office 24\"");

        private void button3_Click(object sender, EventArgs e) =>
            BuildWith(new DesignerMonitorBuilder(), "Designer 32\" 4K");

        // Clone — прототип: глибока копія останнього монітора.
        private void button4_Click(object sender, EventArgs e)
        {
            if (lastMonitor == null)
            {
                MessageBox.Show(this, "Спочатку створіть монітор за допомогою одного з будівельників.", "Clone",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var clone = lastMonitor.Clone();
            clones.Add(clone);
            ShowMonitor(clone, isClone: true);

            // Нумерований список клонів замість рядків між подвійними розділювачами.
            textBox2.Lines = clones.Select((m, i) => $"{i + 1}. {m.Model}").ToArray();
        }
    }
}
