using System;
using HarmonyLib;
using RimWorld;

namespace SimpleLeadership
{
	[HarmonyPatch(typeof(PawnGroupMakerUtility), nameof(PawnGroupMakerUtility.TryGetRandomFactionForCombatPawnGroupWeighted))]
	public static class PawnGroupMakerUtility_TryGetRandomFactionForCombatPawnGroupWeighted_Patch
	{
		public static void Postfix(ref bool __result, IncidentParms parms, ref Faction faction, Predicate<Faction> validator,
			bool allowNonHostileToPlayer, bool allowHidden, bool allowDefeated, bool allowNonHumanlike)
		{
			if (__result || IncidentWorker_RaidEnemy_TryResolveRaidFaction_Patch.ChosenOriginSettlement is null)
			{
				return;
			}
			IncidentWorker_RaidEnemy_TryResolveRaidFaction_Patch.ChosenOriginSettlement = null;
			__result = PawnGroupMakerUtility.TryGetRandomFactionForCombatPawnGroupWeighted(parms, out faction, validator,
				allowNonHostileToPlayer, allowHidden, allowDefeated, allowNonHumanlike);
		}
	}
}
