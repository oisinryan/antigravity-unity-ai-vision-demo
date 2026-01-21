using NUnit.Framework;

/// <summary>
/// Basic EditMode smoke tests for the AI Vision & Smiley Face demo.
/// These ensure the test runner is wired correctly and core scripts compile.
/// </summary>
public class BasicProjectTests
{
    [Test]
    public void Project_SmokeTest_Passes()
    {
        // This test is intentionally minimal – it verifies that
        // the Unity Test Framework is configured and runs without errors.
        Assert.Pass("EditMode test runner is configured correctly.");
    }
}

