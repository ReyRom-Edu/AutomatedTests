using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;

namespace UiTests
{
    public class UITestFixture : IDisposable
    {
        public UIA3Automation Automation { get; }
        public Application Application { get; }

        public UITestFixture()
        {
            Automation = new UIA3Automation();
            Application = Application.Launch("C:\\Temp\\.Sadovskiy\\2025\\AutomatedTests\\TestApp\\bin\\Debug\\net8.0-windows\\TestApp.exe");
        }

        public void Dispose()
        {
            Application.Dispose();
            Automation.Dispose();
        }
    }

    public class UnitTest1 : IClassFixture<UITestFixture>
    {
        UITestFixture fixture;

        public UnitTest1(UITestFixture fixture)
        {
            this.fixture = fixture;
        }

        [Fact]
        public void Test1()
        {
            var window = fixture.Application.GetMainWindow(fixture.Automation);

            var button = window.FindFirstDescendant(c=> c.ByText("Нажми на меня")).AsButton();

            button.Invoke();
        }
    }
}