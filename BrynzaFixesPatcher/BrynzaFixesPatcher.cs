using EntityStates;
using Mono.Cecil;
using System;
using System.Collections.Generic;
using UnityEngine;
namespace BrynzaFixes;

internal static class BrynzaFixesPatcher
{
    public static IEnumerable<string> TargetDLLs
    {
        get
        {
            yield return "RoR2.dll";
        }
    }
    public static void Patch(AssemblyDefinition assembly)
    {
        TypeDefinition baseSkillState = assembly.MainModule.GetType("EntityStates.BaseSkillState");
        if (baseSkillState != null)
        {
            TypeDefinition enterReload = assembly.MainModule.GetType("EntityStates.Bandit2.Weapon.EnterReload");
            TypeDefinition reload = assembly.MainModule.GetType("EntityStates.Bandit2.Weapon.Reload");
            if (reload != null)
            {
                reload.BaseType = baseSkillState;
            }
            if (enterReload != null)
            {
                enterReload.BaseType = baseSkillState;
            }
        }
    }
}