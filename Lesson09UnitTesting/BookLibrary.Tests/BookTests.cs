//using BookLibrary;
//using Xunit;

//namespace BookLibrary.Test;

//public class BookTests
//{
//    [Fact]
//    public void constructor_validpages_setspages()
//    {
//        // Arrange and act
//        var book = new Book("Clean code", 464);

//        // Assert
//        Assert.Equal(464, book.pages);

//    public void Construtor_Zeropages_Throws()
//    {
//        Assert.Throws<ArgumentOutOfRangeException>(() => new Book("Invalid", 0));
//    }
//}
//}
//[Theory]
[Theory]
[InlineData(0)]
[InlineData(-1)]
[InlineData(-50)]

pub


