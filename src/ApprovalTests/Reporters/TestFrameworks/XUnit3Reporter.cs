namespace ApprovalTests.Reporters.TestFrameworks;

public class XUnit3Reporter() :
    AssertReporter(
        "Xunit.Assert, xunit.v3.assert",
        "Equal",
        XUnitStackTraceParser.Attribute)
{
    public readonly static XUnit3Reporter INSTANCE = new();
    static readonly Lazy<bool> isXunit3 = new(IsXunit3);

    static bool IsXunit3() =>
        AppDomain
            .CurrentDomain
            .GetAssemblies()
            .Any(_ => _.GetName().Name is "xunit.v3.core" or "xunit.v3.assert");

    public override bool IsWorkingInThisEnvironment(string forFile) =>
        base.IsWorkingInThisEnvironment(forFile) && isXunit3.Value;

    protected override void InvokeEqualsMethod(Type type, string[] parameters)
    {
        var method = type.GetMethod(areEqual, [typeof(string), typeof(string)])!;
        method.Invoke(null, parameters);
    }
}