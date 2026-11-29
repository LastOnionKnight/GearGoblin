using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;
using GearGoblin.Theme;

namespace GearGoblin.UI.Components;

public static class MetricTile
{
    public const float DefaultHeight = 64f;

    public static void Draw(string label, string value, string detail, Vector4 accent, float width, float height = DefaultHeight)
    {
        var scale = ImGuiHelpers.GlobalScale;
        var size = new Vector2(width, height * scale);
        var origin = ImGui.GetCursorScreenPos();
        var end = origin + size;
        var dl = ImGui.GetWindowDrawList();

        // Frosted card backing
        dl.AddRectFilled(origin, end, ImGui.GetColorU32(TtChrome.Panel), 9f * scale);
        dl.AddRect(origin, end, ImGui.GetColorU32(TtChrome.Line), 9f * scale, ImDrawFlags.RoundCornersAll, 1f);

        // Top subtle highlight line
        dl.AddLine(
            new Vector2(origin.X + 9f * scale, origin.Y + 1f),
            new Vector2(end.X - 9f * scale, origin.Y + 1f),
            ImGui.GetColorU32(new Vector4(1f, 1f, 1f, 0.08f)),
            1f);

        float padX = 12f * scale;
        float padY = 8f * scale;

        // Dot + uppercase label
        var dotCenter = new Vector2(origin.X + padX + 3f, origin.Y + padY + 6f);
        dl.AddCircleFilled(dotCenter, 4f, ImGui.GetColorU32(accent));
        dl.AddText(new Vector2(dotCenter.X + 8f, origin.Y + padY), ImGui.GetColorU32(TtChrome.FgMuted), label);

        // Value
        float valY = origin.Y + padY + 18f * scale;
        dl.AddText(new Vector2(origin.X + padX, valY), ImGui.GetColorU32(TtChrome.Fg), value);

        // Detail
        if (!string.IsNullOrEmpty(detail))
        {
            var detailSize = ImGui.CalcTextSize(detail);
            dl.AddText(new Vector2(end.X - padX - detailSize.X, valY + 2f), ImGui.GetColorU32(accent), detail);
        }

        ImGui.Dummy(size);
    }
}
