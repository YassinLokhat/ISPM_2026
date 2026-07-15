using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Upsilon.Apps.Tools.Statistics.Model;

namespace Upsilon.Apps.Tools.Statistics.GUI
{
   public partial class StatisticSetContainer : UserControl
   {
      [Category("StatisticSetContainer"), Description("The number of entries per page.")]
      public int EntriesPerPage
      {
         get => (int)entriesPerPage_NUD.Value;
         set
         {
            entriesPerPage_NUD.Value = value < 1 ? 1 : value;
         }
      }

      public int PageNumber => (int)page_NUD.Value;

      private readonly List<StatisticSetView> _staticticSetViews = new();

      public StatisticSetContainer()
      {
         InitializeComponent();

         entriesPerPage_NUD.ValueChanged += _entriesPerPage_NUD_ValueChanged;

         EntriesPerPage = 4000;

         page_NUD.ValueChanged += _page_NUD_ValueChanged;
      }

      private void _entriesPerPage_NUD_ValueChanged(object? sender = null, EventArgs? e = null)
      {
         foreach (StatisticSetView view in _staticticSetViews)
         {
            view.LoadGraphs();
         }
      }

      private void _page_NUD_ValueChanged(object? sender, EventArgs e)
      {
         foreach (StatisticSetView view in _staticticSetViews)
         {
            if (view.StatisticSet.Graphs.Count < page_NUD.Value)
            {
               return;
            }

            view.SetGraph((int)page_NUD.Value - 1);
         }

         _updatePages();
      }

      public void Clear()
      {
         container_P.Controls.Clear();
         _staticticSetViews.ForEach(x => { x.Dispose(); });
         _staticticSetViews.Clear();
         page_NUD.Value = 1;
      }

      public void Add(StatisticSet set)
      {
         if (_staticticSetViews.Any(x => x.StatisticSet.Count != set.Count))
         {
            throw new InvalidOperationException("All StatisticSet should be the same count.");
         }

         StatisticSetView view = new(set, this);

         _staticticSetViews.Add(view);
         container_P.SuspendLayout();
         container_P.Controls.Add(view);
         view.Dock = DockStyle.Top;
         view.BringToFront();
         view.Scrolled += _view_Scrolled;
         view.GraphMouseMove += _view_GraphMouseMove;
         view.GraphMouseLeave += _view_GraphMouseLeave;
         container_P.ResumeLayout(true);

         _updatePages();
      }

      private void _updatePages()
      {
         page_NUD.Maximum = _staticticSetViews.Any() ? (_staticticSetViews.First().StatisticSet.Count / EntriesPerPage) + 1 : 1;

         page_L.Text = $"Page                       of {page_NUD.Maximum}";
      }

      private void _view_GraphMouseLeave(object? sender, EventArgs e)
      {
         foreach (StatisticSetView view in _staticticSetViews)
         {
            view.PointTo(-1);
         }
      }

      private void _view_GraphMouseMove(object? sender, MouseEventArgs e)
      {
         foreach (StatisticSetView view in _staticticSetViews)
         {
            view.PointTo(e.X);
         }
      }

      private void _view_Scrolled(object? sender, ScrollEventArgs e)
      {
         foreach (StatisticSetView view in _staticticSetViews)
         {
            if (view != sender)
            {
               view.ScrollTo(e.NewValue);
            }
         }
      }
   }
}
