// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;
using System.Collections.Generic;

public class SendbirdSampleTarget : TargetRules
{
	public SendbirdSampleTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Game;
		ExtraModuleNames.Add("SendbirdSample");
		DefaultBuildSettings = BuildSettingsVersion.V5;
	}
}
