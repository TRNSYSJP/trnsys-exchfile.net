using Qcd.TRNSYS.Studio.PlugIn.Component;

namespace ComponentExchFile.Tests;

/// <summary>
/// Variable の変更の通知
/// </summary>
[TestClass]
public class VariableTests
{
    private static List<string> Changes(Variable variable, Action<Variable> action)
    {
        var names = new List<string>();
        variable.PropertyChanged += (_, e) => names.Add(e.PropertyName);
        action(variable);
        return names;
    }

    /// <summary>
    /// Value、Text、ValueBlock は同じ値なので、どれを変えても 3 つとも通知する
    /// </summary>
    [TestMethod]
    public void 値を変えると同じ値の3つのプロパティを通知する()
    {
        string[] expected = [nameof(Variable.ValueBlock), nameof(Variable.Text), nameof(Variable.Value)];

        CollectionAssert.AreEquivalent(expected, Changes(new Variable("1", "a|b|c|d"), v => v.Value = 2));
        CollectionAssert.AreEquivalent(expected, Changes(new Variable("1", "a|b|c|d"), v => v.Text = "2"));
        CollectionAssert.AreEquivalent(expected, Changes(new Variable("1", "a|b|c|d"), v => v.ValueBlock = "2"));
    }

    [TestMethod]
    public void 同じ値を入れても通知しない()
    {
        Assert.IsEmpty(Changes(new Variable("1", "a|b|c|d"), v => v.Value = 1));
        Assert.IsEmpty(Changes(new Variable("1", "a|b|c|d"), v => v.Text = "1"));
        Assert.IsEmpty(Changes(new Variable("1", "a|b|c|d"), v => v.ValueBlock = "1"));
    }
}
