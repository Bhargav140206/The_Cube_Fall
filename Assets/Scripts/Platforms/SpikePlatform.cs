namespace Descent
{
    /// <summary>Kills the player on touch.</summary>
    public class SpikePlatform : Platform
    {
        protected override void OnPlayerEnter(PlayerController player, bool firstTime)
        {
            player.Die(DeathCause.Spike);
        }
    }
}
