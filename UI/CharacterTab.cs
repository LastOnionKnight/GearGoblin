using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface.Utility;
using GearGoblin.Materia;
using GearGoblin.Core.Materia;
using GearGoblin.Services;
using GearGoblin.Theme;
using GearGoblin.UI.Components;

namespace GearGoblin.UI;

public static class CharacterTab
{
    public static void Draw(Plugin plugin, IPlayerCharacter player)
    {
        var snap = StatReader.ReadCurrent();
        if (snap is null)
        {
            ImGui.TextDisabled("Player data unavailable. Log in to see your Character panel.");
            return;
        }

        var s = snap.Value;
        var profile = JobProfiles.GetOrDefault(s.JobId);
        var mod = LevelTable.Get(s.Level);

        var equipped = plugin.Inventory.ReadEquipped();
        var ilvl = equipped.Count > 0 ? plugin.Inventory.CalculateAverageItemLevel(equipped) : 0;

        float scale = ImGuiHelpers.GlobalScale;
        float availWidth = ImGui.GetContentRegionAvail().X;
        float spacing = 8f * scale;
        float tileWidth = (availWidth - (spacing * 2f)) / 3f;

        // ── Top Metric Cards Row ──────────────────────────────────────────
        MetricTile.Draw("AVERAGE ITEM LEVEL", $"i{ilvl}", $"{equipped.Count}/13 Slots Equipped", TtChrome.GoldBright, tileWidth);
        ImGui.SameLine(0, spacing);
        MetricTile.Draw("CLASS & ROLE", profile.Name, $"{profile.Role}", TtChrome.CobaltBright, tileWidth);
        ImGui.SameLine(0, spacing);
        MetricTile.Draw("CHARACTER LEVEL", $"Lv {s.Level}", $"{player.Name}", TtChrome.Ok, tileWidth);

        ImGui.Spacing();
        ImGui.Spacing();

        TtChrome.Eyebrow(plugin.Fonts, "Substat Profile & Breakpoints");
        TtChrome.Quip(plugin.Fonts, "Derived from equipped gear at i" + ilvl + ". Breakpoint marks show the next tier threshold.");
        ImGui.Spacing();

        DrawGauges(plugin, s, profile, mod);

        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();

        using (plugin.Fonts.JetBrainsMonoBody.PushOrNull())
        {
            ImGui.TextColored(TtChrome.FgMuted, "Materia Advisor calculations provided by GearGoblin.Core engine.");
        }
    }

    private static void DrawGauges(Plugin plugin, StatSnapshot s, JobProfile profile, LevelMod mod)
    {
        if (profile.Role == Role.Crafter)
        {
            DrawGauge(plugin, "Craftsmanship", s.Craftsmanship,
                CraftGatherReference.SoftMax(Substat.Craftsmanship), TtChrome.MatDet,
                "Progress per synthesis step — the crafter's main stat.");
            DrawGauge(plugin, "Control", s.Control,
                CraftGatherReference.SoftMax(Substat.Control), TtChrome.MatCrit,
                "Quality per touch step — drives HQ/collectability.");
            DrawGauge(plugin, "CP", s.CP,
                CraftGatherReference.SoftMax(Substat.CP), TtChrome.MatSps,
                "Crafting points — your ability budget per craft.");
            ImGui.TextColored(TtChrome.FgFaint,
                "Reference maxes are approximate current-tier fully-melded values, not caps.");
            return;
        }
        if (profile.Role == Role.Gatherer)
        {
            DrawGauge(plugin, "Gathering", s.Gathering,
                CraftGatherReference.SoftMax(Substat.Gathering), TtChrome.MatDet,
                "Success rate on gathering attempts — the gatherer's main stat.");
            DrawGauge(plugin, "Perception", s.Perception,
                CraftGatherReference.SoftMax(Substat.Perception), TtChrome.MatCrit,
                "HQ/collectability rating on gathered items.");
            DrawGauge(plugin, "GP", s.GP,
                CraftGatherReference.SoftMax(Substat.GP), TtChrome.MatSps,
                "Gathering points — your ability budget per node.");
            ImGui.TextColored(TtChrome.FgFaint,
                "Reference maxes are approximate current-tier fully-melded values, not caps.");
            return;
        }

        DrawGauge(plugin, "Critical Hit", s.Crit, 3174, TtChrome.MatCrit,
            "Highest-value substat for most jobs — scales both rate and multiplier.");
        DrawGauge(plugin, "Determination", s.Det, 3000, TtChrome.MatDet,
            "No breakpoints — smooth linear value all the way up.");

        if (UsesSks(profile))
        {
            DrawGauge(plugin, "Skill Speed", s.SkS, 904, TtChrome.MatSks,
                "Tune to a GCD tier; points spent between tiers are inert.");
        }
        else if (UsesSps(profile))
        {
            DrawGauge(plugin, "Spell Speed", s.SpS, 904, TtChrome.MatSps,
                "Tune to a GCD tier; points spent between tiers are inert.");
        }

        DrawGauge(plugin, "Direct Hit", s.DH, 2030, TtChrome.MatDh,
            "Raises hit frequency; no breakpoints, flat value per point.");

        if (profile.Role == Role.Tank)
            DrawGauge(plugin, "Tenacity", s.Ten, 2000, TtChrome.MatTen,
                "Tank substat — outgoing damage plus mitigation.");
        else if (profile.Role == Role.Healer)
            DrawGauge(plugin, "Piety", s.Pie, 2000, TtChrome.MatPie,
                "Healer MP sustain — no combat value beyond regen.");
    }

    private static void DrawGauge(Plugin plugin, string name, int val, int cap, Vector4 accent, string note)
    {
        float scale = ImGuiHelpers.GlobalScale;
        float ratio = cap > 0 ? Math.Clamp(val / (float)cap, 0f, 1f) : 0f;
        bool over = val > cap;
        bool near = !over && ratio >= 0.90f;
        var fillColor = over ? TtChrome.Over : (near ? TtChrome.GoldBright : accent);

        float cardWidth = ImGui.GetContentRegionAvail().X;
        float cardHeight = 84f * scale;
        var origin = ImGui.GetCursorScreenPos();
        var end = new Vector2(origin.X + cardWidth, origin.Y + cardHeight);
        var dl = ImGui.GetWindowDrawList();

        // Card backing with frosted alpha
        dl.AddRectFilled(origin, end, ImGui.GetColorU32(TtChrome.Panel), 8f * scale);
        dl.AddRect(origin, end, ImGui.GetColorU32(TtChrome.Line), 8f * scale);

        float padX = 14f * scale;
        float line1Y = origin.Y + 10f * scale;

        // Accent indicator dot
        var dotCenter = new Vector2(origin.X + padX + 3f, line1Y + 7f * scale);
        dl.AddCircleFilled(dotCenter, 4f, ImGui.GetColorU32(accent));

        // Substat Name
        dl.AddText(new Vector2(dotCenter.X + 8f, line1Y), ImGui.GetColorU32(TtChrome.Fg), name);

        // Value / Cap text
        string valStr = val.ToString();
        string capStr = $" / {cap} cap";
        var valSize = ImGui.CalcTextSize(valStr);
        float valX = dotCenter.X + 130f * scale;
        dl.AddText(new Vector2(valX, line1Y), ImGui.GetColorU32(TtChrome.GoldBright), valStr);
        dl.AddText(new Vector2(valX + valSize.X, line1Y), ImGui.GetColorU32(TtChrome.FgFaint), capStr);

        // State Pill
        var stateLabel = over ? "OVER CAP" : (near ? "NEAR CAP" : "OK");
        var stateColor = over ? TtChrome.Over : (near ? TtChrome.Warn : TtChrome.Ok);
        var pillSize = ImGui.CalcTextSize(stateLabel);
        float pillW = pillSize.X + 14f * scale;
        float pillH = pillSize.Y + 4f * scale;
        var pillMax = new Vector2(end.X - padX, line1Y + pillH);
        var pillMin = new Vector2(pillMax.X - pillW, line1Y);
        dl.AddRectFilled(pillMin, pillMax, ImGui.GetColorU32(new Vector4(stateColor.X, stateColor.Y, stateColor.Z, 0.18f)), 4f);
        dl.AddRect(pillMin, pillMax, ImGui.GetColorU32(new Vector4(stateColor.X, stateColor.Y, stateColor.Z, 0.60f)), 4f);
        dl.AddText(new Vector2(pillMin.X + 7f * scale, pillMin.Y + 2f * scale), ImGui.GetColorU32(stateColor), stateLabel);

        // Progress Track
        float trackY = origin.Y + 36f * scale;
        float trackH = 8f * scale;
        var trackMin = new Vector2(origin.X + padX, trackY);
        var trackMax = new Vector2(end.X - padX, trackY + trackH);
        dl.AddRectFilled(trackMin, trackMax, ImGui.GetColorU32(TtChrome.Sink), 4f);
        dl.AddRect(trackMin, trackMax, ImGui.GetColorU32(TtChrome.LineSoft), 4f);

        // Fill bar
        float fillW = (trackMax.X - trackMin.X) * ratio;
        if (fillW > 0f)
        {
            dl.AddRectFilled(trackMin, new Vector2(trackMin.X + fillW, trackMax.Y), ImGui.GetColorU32(fillColor), 4f);
        }

        // Cap Marker at end of track
        var capX = trackMax.X - 1f;
        dl.AddRectFilled(new Vector2(capX, trackMin.Y - 2f), new Vector2(capX + 2f, trackMax.Y + 2f), ImGui.GetColorU32(TtChrome.GoldBright));

        // Note description
        float noteY = origin.Y + 54f * scale;
        dl.AddText(new Vector2(origin.X + padX, noteY), ImGui.GetColorU32(TtChrome.FgMuted), note);

        ImGui.Dummy(new Vector2(cardWidth, cardHeight + 4f * scale));
    }

    internal static bool WantsMateriaTabFocus;

    private static bool UsesSks(JobProfile p) =>
        p.Role == Role.Tank || p.Role == Role.MeleeDps || p.Role == Role.PhysicalRangedDps;

    private static bool UsesSps(JobProfile p) =>
        p.Role == Role.MagicalRangedDps || p.Role == Role.Healer;
}
