using BepInEx;
using EntityStates;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using R2API.Utils;
using RoR2;
using System;
using System.Security;
using System.Security.Permissions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
[assembly: HG.Reflection.SearchableAttribute.OptIn]
[assembly: HG.Reflection.SearchableAttribute.OptInAttribute]
[module: UnverifiableCode]
#pragma warning disable CS0618
#pragma warning restore CS0618
namespace BrynzaFixes
{
    [BepInPlugin(ModGuid, ModName, ModVer)]
    [BepInDependency(R2API.R2API.PluginGUID, R2API.R2API.PluginVersion)]
    [System.Serializable]
    public class BrynzaFixes : BaseUnityPlugin
    {
        public const string ModGuid = "com.brynzananas.brynzafixes";
        public const string ModName = "Brynza Fixes";
        public const string ModVer = "1.0.0";
        public void Awake()
        {
            SetHooks();
            AddWeaponStateMachineToSetStateOnHurtForBrassContraption();
        }
        private void OnDestroy()
        {
            UnSetHooks();
        }
        private bool AddWeaponStateMachineToSetStateOnHurtForBrassContraptionSet;
        private void AddWeaponStateMachineToSetStateOnHurtForBrassContraption()
        {
            if (AddWeaponStateMachineToSetStateOnHurtForBrassContraptionSet) return;
            AddWeaponStateMachineToSetStateOnHurtForBrassContraptionSet = true;
            GameObject BrassContraptionBody = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bell/BellBody.prefab").WaitForCompletion();
            SetStateOnHurt setStateOnHurt = BrassContraptionBody.GetComponent<SetStateOnHurt>();
            EntityStateMachine[] entityStateMachines = BrassContraptionBody.GetComponents<EntityStateMachine>();
            Array.Reverse(entityStateMachines);
            Array.Resize(ref entityStateMachines, entityStateMachines.Length - 1);
            setStateOnHurt.idleStateMachine = entityStateMachines;
        }
        private bool hooksSet;
        private void SetHooks()
        {
            if (hooksSet) return;
            hooksSet = true;
            IL.EntityStates.Bandit2.Weapon.EnterReload.FixedUpdate += TransferActivatorSkillSlot;
            IL.EntityStates.Bandit2.Weapon.Reload.FixedUpdate += TransferActivatorSkillSlot;
            IL.EntityStates.Bandit2.Weapon.Reload.FixedUpdate += ReplacePrimarySkillSlotToActivatorSkillSlot;
            IL.EntityStates.Bandit2.Weapon.Reload.GiveStock += ReplacePrimarySkillSlotToActivatorSkillSlot;
            IL.RoR2.Skills.ReloadSkillDef.OnFixedUpdate += SetActivatorSkillSlotForReloadSKillDef;
            IL.Unity.GeneratedNetworkCode._WritePhysForceInfo_None += GeneratedNetworkCode__WritePhysForceInfo_None;
            IL.Unity.GeneratedNetworkCode._ReadPhysForceInfo_None += GeneratedNetworkCode__ReadPhysForceInfo_None;
        }
        private void UnSetHooks()
        {
            if (!hooksSet) return;
            hooksSet = false;
            IL.EntityStates.Bandit2.Weapon.EnterReload.FixedUpdate -= TransferActivatorSkillSlot;
            IL.EntityStates.Bandit2.Weapon.Reload.FixedUpdate -= TransferActivatorSkillSlot;
            IL.EntityStates.Bandit2.Weapon.Reload.FixedUpdate -= ReplacePrimarySkillSlotToActivatorSkillSlot;
            IL.EntityStates.Bandit2.Weapon.Reload.GiveStock -= ReplacePrimarySkillSlotToActivatorSkillSlot;
            IL.RoR2.Skills.ReloadSkillDef.OnFixedUpdate -= SetActivatorSkillSlotForReloadSKillDef;
            IL.Unity.GeneratedNetworkCode._WritePhysForceInfo_None -= GeneratedNetworkCode__WritePhysForceInfo_None;
            IL.Unity.GeneratedNetworkCode._ReadPhysForceInfo_None -= GeneratedNetworkCode__ReadPhysForceInfo_None;
        }
        private void ReplacePrimarySkillSlotToActivatorSkillSlot(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            while (c.TryGotoNext(MoveType.Before,
                    x => x.MatchCall(typeof(EntityState).GetPropertyGetter(nameof(EntityState.skillLocator))),
                    x => x.MatchLdfld<SkillLocator>(nameof(SkillLocator.primary))
                ))
            {
                c.RemoveRange(2);
                c.Emit(OpCodes.Call, AccessTools.PropertyGetter(typeof(BaseSkillState), nameof(BaseSkillState.activatorSkillSlot)));
            }
        }

        private void SetActivatorSkillSlotForReloadSKillDef(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.After,
                    x => x.MatchCall(typeof(EntityStateCatalog), nameof(EntityStateCatalog.InstantiateState))
                ))
            {
                c.Emit(OpCodes.Dup);
                c.Emit(OpCodes.Ldarg_1);
                c.EmitDelegate(CheckAndSetActivatorSkillSlot);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook failed!");
            }
        }

        private void TransferActivatorSkillSlot(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.After,
                    x => x.MatchNewobj<EntityStates.Bandit2.Weapon.Reload>()
                ))
            {
                c.Emit(OpCodes.Dup);
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate(SetActivatorSkillSlot);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook failed!");
            }
        }
        private void GeneratedNetworkCode__ReadPhysForceInfo_None(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.After,
                    x => x.MatchStfld<PhysForceInfo>(nameof(PhysForceInfo.force))
                ))
            {
                c.Emit(OpCodes.Ldloca, 0);
                c.Emit(OpCodes.Ldarg_0);
                c.EmitDelegate(ReadMissingPhysForceInfoInfo);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook failed!");
            }
        }
        private void GeneratedNetworkCode__WritePhysForceInfo_None(ILContext il)
        {
            ILCursor c = new ILCursor(il);
            if (c.TryGotoNext(MoveType.After,
                    x => x.MatchCall<NetworkWriter>(nameof(NetworkWriter.Write))
                ))
            {
                c.Emit(OpCodes.Ldarg_0);
                c.Emit(OpCodes.Ldarg_1);
                c.EmitDelegate(WriteMissingPhysForceInfoInfo);
            }
            else
            {
                Logger.LogError(il.Method.Name + " IL Hook failed!");
            }
        }
        private static void ReadMissingPhysForceInfoInfo(ref PhysForceInfo physForceInfo, NetworkReader networkReader)
        {
            physForceInfo.ignoreGroundStick = networkReader.ReadBoolean();
            physForceInfo.disableAirControlUntilCollision = networkReader.ReadBoolean();
            physForceInfo.massIsOne = networkReader.ReadBoolean();
        }
        private static void WriteMissingPhysForceInfoInfo(NetworkWriter networkWriter, PhysForceInfo physForceInfo)
        {
            networkWriter.Write(physForceInfo.ignoreGroundStick);
            networkWriter.Write(physForceInfo.disableAirControlUntilCollision);
            networkWriter.Write(physForceInfo.massIsOne);
        }
        private static void SetActivatorSkillSlot(BaseSkillState state1, BaseSkillState state2) => state1.activatorSkillSlot = state2.activatorSkillSlot;
        private static void CheckAndSetActivatorSkillSlot(EntityState entityState, GenericSkill genericSkill)
        {
            ISkillState skillState = entityState as ISkillState;
            if (skillState == null) return;
            skillState.activatorSkillSlot = genericSkill;
        }
    }
}