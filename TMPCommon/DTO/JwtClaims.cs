using System.Security.Claims;

namespace TMPCommon.DTO
{
	public class JwtClaims
	{
		public Dictionary<string, string> Claims { get; set; } = new Dictionary<string, string>();

		public const string UserIdClaimKey = "UserId";

		public string UserIdClaim => GetClaim(UserIdClaimKey)!;

		public JwtClaims(IEnumerable<Claim> claims) 
		{
			foreach(var claim in claims)
			{
				Claims.Add(claim.Type, claim.Value);
			}
		}

		public string? GetClaim(string claimKey)
		{
			if (Claims.TryGetValue(claimKey, out var claimValue))
				return claimValue;
			else
				return null;
		}
	}
}
