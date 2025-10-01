using Library;
using FluentAssertions;
using FluentAssertions.Execution;
using FluentAssertions.Extensions;
using Moq;
using Library.Users;

namespace UnitTests
{
    public class UnitTest
    {
        [Fact]
        public void Sum_3Plus2_Returns5()
        {
            int a= 3; 
            int b= 2;
            int expected = 5;


            int actual = MathLib.Sum(a,b);


            Assert.Equal(expected, actual);
        }

        public static IEnumerable<object[]> GetNumbers()
        {
            yield return new object[] { 1, 2, 3 };
            yield return new object[] { 1, 3, 4 };
        }

      
        [Theory]
        //[InlineData(2, 3, 5)]
        //[InlineData(0, 1, 1)]
        //[InlineData(-3, 3, 0)]
        //[ClassData(typeof(SumDataGenerator))]
        //[MemberData(nameof(GetNumbers))]
        [MemberData(nameof(SumDataGenerator.GetNumbers),MemberType = typeof(SumDataGenerator))]
        public void Sum_Theory(int a, int b, int expected)
        {
            int actual = MathLib.Sum(a, b);

            Assert.Equal(expected, actual);
        }
        public static IEnumerable<object[]> GetUsers()
        {
            yield return new object[] { new User("Ivan", "ivan@mail.ru"), "Ivan ivan@mail.ru" };
            yield return new object[] { new User("Nikolay", "ni@mail.ru"), "Nikolay ni@mail.ru" };
        }

        //[Theory]
        //[MemberData(nameof(GetUsers))]
        //public void GetUserString_Theory(User user, string expected)
        //{
        //    string actual = UserService.GetUserString(user);

        //    Assert.Equal(expected, actual);
        //}

        [Fact]
        public void Div_WithCorrectValues_ReturnResult()
        {
            double a =1, b =3;

            double expected = 0.3;

            double actual = MathLib.Div(a, b);

            Assert.Equal(expected, actual, 0.04);
        }
        [Fact]
        public void Div_WithZeroDivider_ThrowsException()
        {
            double a = 1, b = 0;

            Assert.Throws<DivideByZeroException>(()=> MathLib.Div(a, b));
        }


        //[Fact]
        //public void FluentAssertionsTest()
        //{
        //    string actual = "1Hello World!";
        //    List<int> numbers = new() { 1, 2, 3, -1 };
        //    var action = () => { throw new Exception("Hi-hi"); };
        //    List<User> users = new() { new User("Ivan", "ivan@mail.ru"), new User("Nikolay", "ni@mail.ru") };

        //    new UnitTest().ExecutionTimeOf(x => x.Div_WithZeroDivider_ThrowsException()).Should().BeLessThan(500.Seconds());
        //    DateTime date = new DateTime(2020,05,10,21,20,30);
        //    10.May(2020).At(21, 20, 30).Should().Be(date);

        //    using(new AssertionScope())
        //    {
        //        actual.Should().StartWith("He").And.EndWith("d!").And.Contain("ll").And.HaveLength(12);
        //        numbers.Should().OnlyContain(n => n > 0);
        //        numbers.Should().HaveCount(3);
        //        action.Should().Throw<Exception>().WithMessage("Hi-hi");
        //        actual.Should().NotBeNullOrWhiteSpace();
        //        actual.Should().Be("Hello World!");
        //        actual.Should().BeSameAs(actual);
        //        actual.Should().BeOfType<string>();
        //        numbers.Should().BeInAscendingOrder();
        //        users.Should().AllSatisfy(x =>
        //        {
        //            x.Name.Should().HaveLength(3);
        //            x.Email.Should().NotBeNullOrWhiteSpace();
        //        });
        //    }
        //}
        //[Fact]
        //public void MoqTest()
        //{
        //    var mock = new Mock<IRepository>();
        //    mock.Setup(x => x.GetStrings()).Returns(new List<string>{ "hello", "world" });

        //    var repository = mock.Object;

        //    repository.GetStrings().Should().Contain("hello");

        //    mock.Verify(x=>x.GetStrings(), Times.Once);
        //}
    }
}