namespace FruitShop.Tests.Support;

/// <summary>
/// A hand-rolled <see cref="TimeProvider"/> whose clock is set by the test. Uses UTC as the
/// "local" zone so results don't depend on the machine running the tests.
/// (Microsoft.Extensions.TimeProvider.Testing's FakeTimeProvider does the same job if you prefer a package.)
/// </summary>
public sealed class StubTimeProvider : TimeProvider
{
    private DateTimeOffset _utcNow;

    public StubTimeProvider(DateTimeOffset utcNow) => _utcNow = utcNow;

    public void SetUtcNow(DateTimeOffset utcNow) => _utcNow = utcNow;

    public override DateTimeOffset GetUtcNow() => _utcNow;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public static StubTimeProvider At(int year, int month, int day, int hour = 0, int minute = 0, int second = 0) =>
        new(new DateTimeOffset(year, month, day, hour, minute, second, TimeSpan.Zero));
}