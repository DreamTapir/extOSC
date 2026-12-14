/* Copyright (c) 2024 dr. ext (Vladimir Sigalkin) */

using UnityEditor;
#if UNITY_2021_2_OR_NEWER
using UnityEditor.Build;
#endif

using System;
using System.Linq;

namespace extOSC.Editor
{
	[InitializeOnLoad]
	public static class OSCDefinesManager
	{
		#region Static Private Vars

		private const string DefaultDefine = "EXTOSC";

		#endregion

		#region Constructor Methods

		static OSCDefinesManager()
		{
			if (!HasDefine(DefaultDefine))
				SetDefine(DefaultDefine, true);
		}

		#endregion

		#region Static Public Methods

		public static void SetDefine(string define, bool active)
		{
			// Get all defines groups.
			var buildTargets = (BuildTargetGroup[]) Enum.GetValues(typeof(BuildTargetGroup));
			foreach (var targetGroup in buildTargets)
			{
				if (!CheckBuildTarget(targetGroup)) continue;

				// Get all defines.
#if UNITY_2021_2_OR_NEWER
				var namedBuildTarget = NamedBuildTarget.FromBuildTargetGroup(targetGroup);
				var definesString = PlayerSettings.GetScriptingDefineSymbols(namedBuildTarget);
#else
				var definesString = PlayerSettings.GetScriptingDefineSymbolsForGroup(targetGroup);
#endif
				var defines = definesString.Split(';').ToList();

				// Setup defines.
				if (active)
				{
					if (!defines.Contains(define))
						defines.Add(define);
				}
				else
				{
					defines.Remove(define);
				}

				// Store new defines.
#if UNITY_2021_2_OR_NEWER
				PlayerSettings.SetScriptingDefineSymbols(namedBuildTarget, string.Join(";", defines));
#else
				PlayerSettings.SetScriptingDefineSymbolsForGroup(targetGroup, string.Join(";", defines));
#endif
			}
		}

		public static bool HasDefine(string define)
		{
			// Get current define group.
			var currentBuildTarget = EditorUserBuildSettings.selectedBuildTargetGroup;
			
#if UNITY_2021_2_OR_NEWER
			if (currentBuildTarget == BuildTargetGroup.Unknown)
				return false;

			var namedBuildTarget = NamedBuildTarget.FromBuildTargetGroup(currentBuildTarget);
			var definesString = PlayerSettings.GetScriptingDefineSymbols(namedBuildTarget);
#else
			var definesString = PlayerSettings.GetScriptingDefineSymbolsForGroup(currentBuildTarget);
#endif
			var defines = definesString.Split(';');

			// Check contain defines.
			return defines.Contains(define);
		}

		#endregion

		#region Static Private Methods

		private static bool CheckBuildTarget(BuildTargetGroup buildTarget)
		{
			// Not available in Unknown.
			if (buildTarget == BuildTargetGroup.Unknown)
				return false;

			// Or Obsolete.
			var buildTargetString = buildTarget.ToString();
			var field = typeof(BuildTargetGroup).GetField(buildTargetString);
			return !Attribute.IsDefined(field, typeof(ObsoleteAttribute), true);
		}

		#endregion
	}
}
