using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using DevFlow_Desktop.Models;

namespace DevFlow_Desktop.Components
{
    public partial class KanbanBorder : UserControl
    {
        public static readonly DependencyProperty ColumnsProperty =
            DependencyProperty.Register(nameof(Columns), typeof(IEnumerable<KanbanColumn>),
                typeof(KanbanBorder), new PropertyMetadata(null));

        public IEnumerable<KanbanColumn> Columns
        {
            get => (IEnumerable<KanbanColumn>)GetValue(ColumnsProperty);
            set => SetValue(ColumnsProperty, value);
        }

        public KanbanBorder()
        {
            InitializeComponent();
        }
    }
}
