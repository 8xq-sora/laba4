using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Core;


namespace WinFormsApp
{
    public partial class DiagramForm : Form
    {
        private Jerboa _jerboa;

        public DiagramForm(Jerboa jerboa)
        {
            InitializeComponent();
            _jerboa = jerboa;
            this.Text = $"Диаграмма тушканчика {jerboa.Name}";
            InitializeChart();
        }

        private void InitializeChart()
        {
            // Создаем и настраиваем Chart
            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;
            chart.Size = new Size(500, 400);

            // Создаем область для диаграммы
            ChartArea chartArea = new ChartArea("MainArea");
            chart.ChartAreas.Add(chartArea);

            // Настраиваем ось X
            chartArea.AxisX.Title = "Действия";
            chartArea.AxisX.Interval = 1;

            // Настраиваем ось Y
            chartArea.AxisY.Title = "Количество";
            chartArea.AxisY.Minimum = 0;

            // Создаем серию для поглаживаний
            Series seriesTouches = new Series("Поглаживания");
            seriesTouches.ChartType = SeriesChartType.Column;
            seriesTouches.Color = Color.LightBlue;
            seriesTouches.Points.AddXY("", _jerboa.countOfTouches);

            // Создаем серию для кормлений
            Series seriesFeedings = new Series("Кормления");
            seriesFeedings.ChartType = SeriesChartType.Column;
            seriesFeedings.Color = Color.LightGreen;
            seriesFeedings.Points.AddXY("", _jerboa.countOfFeedings);

            // Добавляем серии в диаграмму
            chart.Series.Add(seriesTouches);
            chart.Series.Add(seriesFeedings);

            // Настраиваем легенду
            Legend legend = new Legend();
            legend.Docking = Docking.Bottom;
            chart.Legends.Add(legend);

            // Добавляем заголовок
            Title title = new Title($"Статистика тушканчика {_jerboa.Name}");
            title.Font = new Font("Arial", 12, FontStyle.Bold);
            chart.Titles.Add(title);

            // Добавляем Chart на форму
            this.Controls.Add(chart);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // DiagramForm
            // 
            this.ClientSize = new System.Drawing.Size(534, 461);
            this.Name = "DiagramForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
        }
    }
}
