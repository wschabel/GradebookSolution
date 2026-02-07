using System;
using System.Collections.Generic;

namespace GradebookApp.Tests
{
    public class GradebookTests
    {
        [Fact]
        public void AddGrade_WhenInputLessThanZero_ShouldReturnArgumentException()
        {
            // Arrange
            Gradebook sut = new Gradebook();

            // Act
            Action action = () => sut.AddGrade(-5);

            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => action());
        }

        [Fact]
        public void AddGrade_WhenInputInRange_ShouldAddGrade()
        {
            // Arrange
            Gradebook sut = new Gradebook();
            int starting = sut.GetCount();
            int expected = starting + 1;

            // Act
            sut.AddGrade(90);

            // Assert
            Assert.Equal(expected, sut.GetCount());
        }

        [Fact]
        public void GetAverage_WhenGradesEntered_ReturnsCorrectValue()
        {
            // Arrange
            Gradebook sut = new Gradebook();
            double expectedValue = 50.00;

            // Act
            for(int i = 1; i < 10; i++)
            {
                sut.AddGrade(i * 10);
            }
            double actualValue = sut.GetAverage();

            //Assert
            Assert.Equal(expectedValue, actualValue, 2);
        }

        [Fact]
        public void GetHighest_WhenGradesEntered_ReturnsCorrectValue()
        {
            // Arrange
            Gradebook sut = new Gradebook();
            double expectedValue = 90;

            // Act
            for (int i = 1; i < 10; i++)
            {
                sut.AddGrade(i * 10);
            }
            double actualValue = sut.GetHighest();

            //Assert
            Assert.Equal(expectedValue, actualValue);
        }

        [Fact]
        public void GetLowest_WhenGradesEntered_ReturnsCorrectValue()
        {
            // Arrange
            Gradebook sut = new Gradebook();
            double expectedValue = 10;

            // Act
            for (int i = 1; i < 10; i++)
            {
                sut.AddGrade(i * 10);
            }
            double actualValue = sut.GetLowest();

            //Assert
            Assert.Equal(expectedValue, actualValue);
        }
    }
}