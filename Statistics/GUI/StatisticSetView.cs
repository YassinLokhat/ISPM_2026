using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Upsilon.Apps.Tools.Statistics.Model;

namespace Upsilon.Apps.Tools.Statistics.GUI
{
   public partial class StatisticSetView : UserControl
   {
      public event EventHandler<ScrollEventArgs>? Scrolled;
      public event EventHandler<MouseEventArgs>? GraphMouseMove;
      public event EventHandler<EventArgs>? GraphMouseLeave;

      public StatisticSet StatisticSet { get; set; }

      private readonly StatisticSetContainer _statisticSetContainer;

      public StatisticSetView(StatisticSet statisticSet, StatisticSetContainer statisticSetContainer)
      {
         InitializeComponent();

         StatisticSet = statisticSet;
         _statisticSetContainer = statisticSetContainer;
         Name = StatisticSet.ValueName;

         PointTo(-1);
         LoadGraphs();

         graph_PB.Size = new Size(1, 100);

         graph_PB.MouseMove += _graph_PB_MouseMove;
         graph_PB.MouseLeave += _graph_PB_MouseLeave;
         graphContainer_P.Scroll += _graphContainer_P_Scroll;
         graphContainer_P.MouseWheel += _graphContainer_P_MouseWheel;
      }

      public void SetGraph(int index = 0)
      {
         try
         {
            graph_PB.Image = StatisticSet.Graphs[index];
            graph_PB.Size = graph_PB.Image.Size;
            ScrollTo(0);
         }
         catch { }
      }

      public void LoadGraphs()
      {
         _ = Task.Run(() => { _loadGraphs(); });
      }

      private void _loadGraphs()
      {
         StatisticSet.ComputeFirstGraph(_statisticSetContainer.EntriesPerPage);

         graph_PB.Invoke(() =>
         {
            SetGraph();
         });

         StatisticSet.ComputeOtherGraphs(_statisticSetContainer.EntriesPerPage);
      }

      private void _graphContainer_P_MouseWheel(object? sender, MouseEventArgs e)
      {
         _graphContainer_P_Scroll(this, new ScrollEventArgs(type: ScrollEventType.ThumbPosition,
             oldValue: graphContainer_P.HorizontalScroll.Value,
             newValue: graphContainer_P.HorizontalScroll.Value,
             scroll: ScrollOrientation.HorizontalScroll));
      }

      public void ScrollTo(int value)
      {
         if (value > graphContainer_P.HorizontalScroll.Maximum)
         {
            value = graphContainer_P.HorizontalScroll.Maximum;
         }

         graphContainer_P.HorizontalScroll.Value = value;
      }

      public void PointTo(int index)
      {
         if (index == -1)
         {
            value_TB.Text = StatisticSet.ValueName;
            graphMax_TB.Text = StatisticSet.GraphMax.ToString();
            minimum_TB.Text = StatisticSet.Minimum.ToString();
            maximum_TB.Text = StatisticSet.Maximum.ToString();
            average_TB.Text = StatisticSet.Average.ToString();
            sigma_TB.Text = StatisticSet.Sigma.ToString();
         }
         else
         {
            value_TB.Text = StatisticSet.GetStringAt(((_statisticSetContainer.PageNumber - 1) * _statisticSetContainer.EntriesPerPage) + index);
         }
      }

      private void _graphContainer_P_Scroll(object? sender, ScrollEventArgs e)
      {
         if (e.ScrollOrientation != ScrollOrientation.HorizontalScroll)
         {
            return;
         }

         Scrolled?.Invoke(this, e);
      }

      private void _graph_PB_MouseLeave(object? sender, EventArgs e)
      {
         GraphMouseLeave?.Invoke(this, e);
      }

      private void _graph_PB_MouseMove(object? sender, MouseEventArgs e)
      {
         GraphMouseMove?.Invoke(this, e);
      }
   }
}
