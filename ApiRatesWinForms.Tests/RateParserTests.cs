using NUnit.Framework;

namespace ApiRatesWinForms.Tests
{
    public class RateParserTests
    {
        [Test]
        public void ValidResponse_ReturnsRate()
        {
            var json = """{"result":"success","rates":{"UAH":41.5}}""";

            var ok = RateParser.TryGetRate(json, "UAH", out var rate, out _);

            Assert.That(ok, Is.True);
            Assert.That(rate, Is.EqualTo(41.5));
        }

        [TestCase("not json", TestName = "ItisNotJsonRate_ReturnsError")]
        [TestCase("""{"result":"success"}""", TestName = "SuccessRate_ReturnsError")]
        [TestCase("""{"result":"error","rates":{"UAH":41.5}}""", TestName = "FortyOnePointFiveRate_ReturnsError")]
        [TestCase("""{"result":"success","rates":{"EUR":1}}""", TestName = "OneRate_ReturnsError")]
        [TestCase("""{"result":"success","rates":{"UAH":0}}""", TestName = "ZeroRate_ReturnsError")]
        [TestCase("""{"result":"success","rates":{"UAH":-1}}""", TestName = "MinusOneRate_ReturnsError")]
        
        public void InvalidResponse_ReturnsError(string json)
        {
            var ok = RateParser.TryGetRate(json, "UAH", out _, out var error);

            Assert.That(ok, Is.False);
            Assert.That(error, Is.Not.Empty);
        }
        [Test]
        public void NearZeroRate_IsAccepted()
        {
            var json = """{"result":"success","rates":{"UAH":0.01}}""";

            var ok = RateParser.TryGetRate(json, "UAH", out var rate, out _);

            Assert.That(ok, Is.True);
            Assert.That(rate, Is.EqualTo(0.01));
        }
    }
}