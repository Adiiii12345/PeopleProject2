using NUnit.Framework;
using PeopleProject;
using System;

namespace PeopleProject.Tests
{
	[TestFixture]
	public class PeopleTests
	{
		private People _people;

		[SetUp]
		public void Setup()
		{
			_people = new People();
		}

		[Test]
		public void UjSzemely_NegativeAge_ThrowsArgumentException()
		{
			Assert.Throws<ArgumentException>(() => _people.UjSzemely(-5));
		}

		[Test]
		public void AtlagEletkor_EmptyList_ThrowsInvalidOperationException()
		{
			Assert.Throws<InvalidOperationException>(() => _people.AtlagEletkor(10, 20));
		}

		[Test]
		public void AtlagEletkor_MinGreaterThanMax_ThrowsArgumentException()
		{
			_people.UjSzemely(10);
			Assert.Throws<ArgumentException>(() => _people.AtlagEletkor(50, 20));
		}

		[Test]
		public void AtlagEletkor_NegativeParameters_ThrowsArgumentException()
		{
			_people.UjSzemely(10);
			Assert.Throws<ArgumentException>(() => _people.AtlagEletkor(-5, 10));
		}

		[Test]
		public void AtlagEletkor_ValidRange_ReturnsCorrectAverage()
		{
			_people.UjSzemely(10);
			_people.UjSzemely(20);
			_people.UjSzemely(30);
			_people.UjSzemely(100);

			double result = _people.AtlagEletkor(0, 50);

			Assert.That(result, Is.EqualTo(20));
		}

		[Test]
		public void AtlagEletkor_SpecificRange_ReturnsCorrectAverage()
		{
			_people.UjSzemely(12);
			_people.UjSzemely(14);
			_people.UjSzemely(55);

			double result = _people.AtlagEletkor(10, 20);

			Assert.That(result, Is.EqualTo(13));
		}
	}
}