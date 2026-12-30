using HarmonyLib;
using MelonLoader;
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace NovaLandsTextReplacement
{
    public class Patches
    {
        public static Type TMP_Text = GetTMP_TextDynamic();
        public static Assembly assembly = GetAssembly();
        private static MelonPreferences_Category TextReplacement;
        private static MelonPreferences_Entry<Dictionary<string, string>> Replacements;
        private static Assembly GetAssembly()
        {
            Assembly assembly1 = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(x => x.GetName().Name == "Assembly-CSharp");
            if (assembly1 != null)
            {
                return assembly1;
            }
            throw new NullReferenceException("Could not locate main assembly");
        }
        private static Type GetTMP_TextDynamic()
        {
            Assembly textMeshProAssembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(x => x.GetName().Name == "Unity.TextMeshPro");

            if (textMeshProAssembly == null)
            {
                throw new DllNotFoundException($"Could not locate assembly: \"Unity.TextMeshPro, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null\"");
            }

            return textMeshProAssembly.GetType("Il2CppTMPro.TMP_Text") ?? textMeshProAssembly.GetType("TMPro.TMP_Text");
        }

        public static unsafe void Init()
        {
            Core.harmony.Patch(typeof(Text).GetMethod("set_text"), new HarmonyMethod(Core.GetMethod(nameof(TextPatch))));
            Core.harmony.Patch(typeof(TextMesh).GetMethod("set_text"), new HarmonyMethod(Core.GetMethod(nameof(TextPatch))));
            Core.harmony.Patch(TMP_Text.GetMethod("set_text"), new HarmonyMethod(Core.GetMethod(nameof(TextPatch))));
            TextReplacement = MelonPreferences.CreateCategory("Text Replacement");
            Replacements = TextReplacement.CreateEntry("Replacements", new Dictionary<string,string> { { "Example Text 1", "Replacement Text 1"}, { "Example Text 2", "Replacement Text 2" }, });
        }
        internal static void TextPatch(ref string value)
        {
            if (Replacements.Value.Keys.Contains(value))
            {
                value = Replacements.Value[value];
            }
        }
    }
}