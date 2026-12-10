using Xunit;
using Detector = FizzBuzzDetectorProject.FizzBuzzDetector;

namespace FizzBuzzDetectorUnitTests
{
    public class FizzBuzzDetectorTests
    {
        
        [Fact]
        public void GetOverlappings_ReplacesWordsInProvidedExample_Should_ReturnCorrectResult()
        {
            // Arrange
            var input = "Mary had a little lamb\r\nLittle lamb, little lamb\r\nMary had a little lamb\r\nIt's fleece was white as snow\r\n";
            var expected = "Mary had Fizz little Buzz\r\nFizz lamb, little Fizz\r\nBuzz had Fizz little lamb\r\nFizzBuzz fleece was Fizz as Buzz\r\n";

            //Act
            var result = new Detector().getOverlappings(input);

            //Assert
            Assert.Equal(expected, result.Value);
            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void GetOverlappings_PreservesWhitespaceAndDoesNotCountPunctuation_Should_ReturnCorrectResult()
        {
            // Arrange
            var input = "one !!!  two\tthree\r\nfour five";
            var expected = "one !!!  two\tFizz\r\nfour Buzz";
            
            // Act
            var result = new Detector().getOverlappings(input);

            // Assert
            Assert.Equal(expected, result.Value);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetOverlappings_ProcessesFinalWordWithoutTrailingWhitespace_Should_ReturnCorrectResult()
        {
            // Arrange
            var input = "one two three";

            // Act
            var result = new Detector().getOverlappings(input);

            // Assert
            Assert.Equal("one two Fizz", result.Value);
            Assert.Equal(1, result.Count);
        }

        [Fact]
        public void GetOverlappings_PreservesInputWithOnlyPunctuationAndWhitespace_Should_ReturnCorrectResult()
        {
            // Arrange
            const string input = "!!!\t???  ...";

            //Act
            var result = new Detector().getOverlappings(input);

            //Assert
            Assert.Equal(input, result.Value);
            Assert.Equal(0, result.Count);
        }

        [Fact]
        public void GetOverlappings_ResetsStateBetweenCallsOnSameInstance_Should_ReturnCorrectResult()
        {
            // Arrange
            var detector = new Detector();

            // Act
            var firstResult = detector.getOverlappings("one two three");
            var secondResult = detector.getOverlappings("one two three");
            
            // Assert
            Assert.Equal(firstResult.Value, secondResult.Value);
            Assert.Equal(firstResult.Count, secondResult.Count);
        }
    }
}
