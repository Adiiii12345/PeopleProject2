using System;
using System.Collections.Generic;
using System.Linq;

namespace PeopleProject
{
	public class People
	{

		private List<int> eletkorok;


		public People()
		{
			eletkorok = new List<int>();
		}


		public void UjSzemely(int eletkor)
		{

			if (eletkor < 0)
			{
				throw new ArgumentException("Az életkor nem lehet negatív.");
			}
			eletkorok.Add(eletkor);
		}


		public double AtlagEletkor(int minEletkor, int maxEletkor)
		{

			if (eletkorok.Count == 0)
			{
				throw new InvalidOperationException("A lista üres.");
			}

			if (minEletkor < 0 || maxEletkor < 0 || minEletkor > maxEletkor)
			{
				throw new ArgumentException("Érvénytelen intervallum.");
			}


			var filteredPeople = eletkorok.Where(age => age >= minEletkor && age <= maxEletkor).ToList();

			if (filteredPeople.Count == 0) return 0;

			return filteredPeople.Average();
		}
	}
}