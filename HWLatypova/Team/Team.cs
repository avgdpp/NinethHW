namespace HWLatypova.Team
{
    internal class Team
    {
        private ushort _memberCount;
        private Country _teamCountry;
        public Team(ushort memberCount, Country teamCountry)
        {
            _memberCount = memberCount;
            _teamCountry = teamCountry;
        }
    }
}
