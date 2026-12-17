using KB2461_BindingListItemToField.Infrastructure;
using System;
using System.Collections.ObjectModel;

namespace KB2461_BindingListItemToField.Model
{
	public class SampleDataItem : ObservableObject
	{
		private String _name;

		public String Name
		{
			get { return _name; }
			set { _name = value; OnPropertyChanged(); }
		}

		private ObservableCollection<SampleDataItem> _children;

		public ObservableCollection<SampleDataItem> Children
		{
			get { return _children; }
			set { _children = value; OnPropertyChanged(); }
		}

		public SampleDataItem()
		{

		}
	}
}
