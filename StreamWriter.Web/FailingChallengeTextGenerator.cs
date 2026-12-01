namespace StreamWriter.Web
{
    public class FailingDailyChallengeTextGenerator : IDailyChallengeTextGenerator
    {
        private readonly double _ratio;
        private readonly IDailyChallengeTextGenerator _inner;

        public FailingDailyChallengeTextGenerator(double ratio, IDailyChallengeTextGenerator inner)
        {
            _ratio = ratio;
            _inner = inner;
        }

        public Task<string> GetText()
        {
            if (Random.Shared.NextDouble() < _ratio)
            {
                throw new Exception("Simulated failure");
            }

            return _inner.GetText();
        }
    }
}