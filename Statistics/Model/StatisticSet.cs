using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Upsilon.Apps.Tools.Statistics.Model
{
   public class StatisticSet : Dictionary<string, double>
   {
      public string KeyName { get; private set; }
      public string ValueName { get; private set; }

      public double Minimum => Values.Min();
      public double Maximum => Values.Max();
      public int GraphMax => (((int)Maximum / 10) + 1) * 10;

      private double _average = 0;
      public double Average
      {
         get
         {
            if (_average == 0)
            {
               _computeStats();
            }

            return _average;
         }
      }

      private double _sigma = 0;
      public double Sigma
      {
         get
         {
            if (_sigma == 0)
            {
               _computeStats();
            }

            return _sigma;
         }
      }

      public List<Bitmap> Graphs { get; private set; }

      public StatisticSet(string keyName, string valueName, IEnumerable<string> keys, IEnumerable<double> values)
      {
         KeyName = keyName;
         ValueName = valueName;
         Graphs = new List<Bitmap>();

         if (keys == null) throw new ArgumentNullException(nameof(keys));
         if (values == null) throw new ArgumentNullException(nameof(values));
         if (keys.Count() != values.Count()) throw new ArgumentException($"{keys.Count()} values expected", nameof(values));

         for (int i = 0; i < keys.Count(); i++)
         {
            this[keys.ElementAt(i)] = values.ElementAt(i);
         }
      }

      public void ComputeFirstGraph(int entriesPerPage)
      {
         Graphs.ForEach(x => { x.Dispose(); });
         Graphs.Clear();
         Graphs.Add(_getGraph(Values.Take(entriesPerPage).ToArray()));
      }

      public void ComputeOtherGraphs(int entriesPerPage)
      {
         foreach (double[] values in Values.Skip(entriesPerPage).Chunk(entriesPerPage))
         {
            Graphs.Add(_getGraph(values));
         }
      }

      private Bitmap _getGraph(double[] values)
      {
         Bitmap graph = new(values.Length, 100);

         using (Graphics g = Graphics.FromImage(graph))
         {
            byte max = (byte)(graph.Height * Maximum / GraphMax);
            byte avrg = (byte)(graph.Height * Average / GraphMax);
            byte min = (byte)(graph.Height * Minimum / GraphMax);

            g.FillRectangle(brush: new SolidBrush(Color.LightYellow),
                x: 0,
                y: graph.Height - max,
                width: values.Length,
                height: max);

            g.FillRectangle(brush: new SolidBrush(Color.LightGreen),
                x: 0,
                y: graph.Height - avrg,
                width: values.Length,
                height: avrg);

            g.FillRectangle(brush: new SolidBrush(Color.LightGreen),
                x: 0,
                y: graph.Height - avrg,
                width: values.Length,
                height: avrg);

            for (int i = 0; i < values.Length; i++)
            {
               double value = values[i] / GraphMax;

               byte red = (byte)(0xFF * value);
               byte blue = (byte)(0xFF * value);
               blue = (byte)(0xFF - blue);

               byte height = (byte)(graph.Height * value);

               Color c = Color.FromArgb(alpha: 0xFF,
                   red: red,
                   green: 0,
                   blue: blue);
               Pen pen = new(color: c, width: 1);

               Point from = new(x: i, y: graph.Height - height);
               Point to = new(x: i, y: graph.Height);

               g.DrawLine(pen: pen,
                   pt1: from,
                   pt2: to);
            }

            g.DrawLine(pen: Pens.Red,
                pt1: new Point(0, graph.Height - max),
                pt2: new Point(values.Length, graph.Height - max));

            g.DrawLine(pen: Pens.Green,
                pt1: new Point(0, graph.Height - avrg),
                pt2: new Point(values.Length, graph.Height - avrg));

            g.DrawLine(pen: Pens.DarkBlue,
                pt1: new Point(0, graph.Height - min),
                pt2: new Point(values.Length, graph.Height - min));
         }

         return graph;
      }

      private void _computeStats()
      {
         if (Values.Any())
         {
            double average = Values.Average();
            double sum = Values.Sum(d => Math.Pow(d - average, 2));

            _average = average;
            _sigma = Math.Sqrt(sum / Values.Count);
         }
         else
         {
            _average = 0;
            _sigma = 0;
         }
      }

      public string GetStringAt(int index)
      {
         return index < 0 || index >= Values.Count
             ? string.Empty
             : $"{KeyName} : {Keys.ElementAt(index)} - {ValueName} : {Values.ElementAt(index)}";
      }
   }
}
