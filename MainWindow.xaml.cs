using System;
using System.Windows;

namespace PeopleProject
{
	public partial class MainWindow : Window
	{

		private People peopleList;

		public MainWindow()
		{
			InitializeComponent();
			peopleList = new People();
		}

		private void BtnAdd_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (int.TryParse(txtAge.Text, out int age))
				{
					peopleList.UjSzemely(age);
					MessageBox.Show("Sikeres felvétel!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
					txtAge.Clear();
				}
				else
				{
					MessageBox.Show("Kérlek egész számot adj meg!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
			catch (ArgumentException ex)
			{

				MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}


		private void BtnAvg_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (int.TryParse(txtMin.Text, out int min) && int.TryParse(txtMax.Text, out int max))
				{
					double avg = peopleList.AtlagEletkor(min, max);


					lblResult.Text = $"Eredmény: {avg:F2}";
					MessageBox.Show($"Az átlagéletkor: {avg:F2}", "Eredmény", MessageBoxButton.OK, MessageBoxImage.Information);
				}
				else
				{
					MessageBox.Show("Kérlek érvényes számokat adj meg a min/max mezőkben!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}
	}
}