// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class LongCats : ModuleRules
{
	public LongCats(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"LongCats",
			"LongCats/Variant_Platforming",
			"LongCats/Variant_Platforming/Animation",
			"LongCats/Variant_Combat",
			"LongCats/Variant_Combat/AI",
			"LongCats/Variant_Combat/Animation",
			"LongCats/Variant_Combat/Gameplay",
			"LongCats/Variant_Combat/Interfaces",
			"LongCats/Variant_Combat/UI",
			"LongCats/Variant_SideScrolling",
			"LongCats/Variant_SideScrolling/AI",
			"LongCats/Variant_SideScrolling/Gameplay",
			"LongCats/Variant_SideScrolling/Interfaces",
			"LongCats/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
