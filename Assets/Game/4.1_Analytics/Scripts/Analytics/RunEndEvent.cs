namespace Game
{
	public class RunEndEvent : Unity.Services.Analytics.Event
	{
		public RunEndEvent() : base("runEnd")
		{
		}

		public int UserScore { set { SetParameter("userScore", value); } }
	}
}