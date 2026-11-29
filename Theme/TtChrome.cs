// Theme/TtChrome.cs
//
// Track 3 Phase 3 chrome module. Aligns the plugin with the Tonberry Tactics
// web application design language (cobalt+gold dark panels).

using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace GearGoblin.Theme;

public static class TtChrome
{
    // ── Phase 3 Palette ──────────────────────────────────────────────────

    // Background & Panels (Translucent for Glasswork Direct3D 11 glass surface)
    public static readonly Vector4 Bg       = Rgba(0x0a, 0x13, 0x20, 0.40f);
    public static readonly Vector4 Bg2      = Rgba(0x0d, 0x18, 0x28, 0.50f);
    public static readonly Vector4 Panel    = Rgba(0x10, 0x1d, 0x30, 0.55f);
    public static readonly Vector4 Panel2   = Rgba(0x14, 0x25, 0x39, 0.65f);
    public static readonly Vector4 Sink     = Rgba(0x0a, 0x14, 0x22, 0.45f);

    // Lines & Borders
    public static readonly Vector4 Line       = Rgb(0x22, 0x38, 0x4f); // #22384f
    public static readonly Vector4 LineSoft   = Rgb(0x1a, 0x2c, 0x40); // #1a2c40
    public static readonly Vector4 LineGold   = Rgba(0xc9, 0xa2, 0x27, 0.30f);
    public static readonly Vector4 LineCobalt = Rgba(0x2d, 0x6c, 0xdf, 0.35f);

    // Accents
    public static readonly Vector4 Gold       = Rgb(0xc9, 0xa2, 0x27); // #C9A227
    public static readonly Vector4 GoldBright = Rgb(0xe5, 0xc2, 0x4e); // #E5C24E
    public static readonly Vector4 GoldDim    = Rgb(0x8a, 0x73, 0x20); // #8A7320

    public static readonly Vector4 Cobalt       = Rgb(0x2d, 0x6c, 0xdf); // #2D6CDF
    public static readonly Vector4 CobaltBright = Rgb(0x4a, 0x8b, 0xff); // #4A8BFF
    public static readonly Vector4 CobaltDeep   = Rgb(0x1b, 0x3f, 0x8c); // #1B3F8C

    public static readonly Vector4 Tonberry   = Rgb(0x9b, 0xc0, 0x63); // #9bc063

    // Semantic
    public static readonly Vector4 MatCrit = Rgb(0xd6, 0x55, 0x63); // #D65563
    public static readonly Vector4 MatDh   = Rgb(0xe0, 0x86, 0x3c); // #E0863C
    public static readonly Vector4 MatDet  = Rgb(0xe5, 0xc2, 0x4e); // #E5C24E
    public static readonly Vector4 MatSks  = Rgb(0x4a, 0x8b, 0xff); // #4A8BFF
    public static readonly Vector4 MatSps  = Rgb(0xa0, 0x6f, 0xd6); // #A06FD6
    public static readonly Vector4 MatTen  = Rgb(0x8f, 0xbe, 0x5a); // #8FBE5A
    public static readonly Vector4 MatPie  = Rgb(0x3f, 0xb6, 0xa8); // #3FB6A8

    // Text & Foreground
    public static readonly Vector4 Fg       = Rgb(0xe7, 0xee, 0xf6); // #E7EEF6
    public static readonly Vector4 Fg2      = Rgb(0xaf, 0xc0, 0xd2); // #AFC0D2
    public static readonly Vector4 FgMuted  = Rgb(0x7c, 0x90, 0xa6); // #7C90A6
    public static readonly Vector4 FgFaint  = Rgb(0x56, 0x70, 0x8a); // #56708a

    // Semantic
    public static readonly Vector4 Ok    = Rgb(0x3a, 0x9d, 0x6e); // #3A9D6E
    public static readonly Vector4 Warn  = Rgb(0xe0, 0xa2, 0x3c); // #E0A23C
    public static readonly Vector4 Over  = Rgb(0xc0, 0x55, 0x6b); // #C0556B
    public static readonly Vector4 Err   = Rgb(0xc0, 0x55, 0x6b); // #C0556B

    // ── Glyphs ───────────────────────────────────────────────────────────

    public const string GlyphEyebrow = "»";   // section heading
    public const string GlyphForward = "▶";   // active / forward
    public const string GlyphCorner  = "◆";   // corner marker

    // ── Style stack ─────────────────────────────────────────────────────

    private const int StackDepth = 12;

    public static void Push()
    {
        ImGui.PushStyleColor(ImGuiCol.WindowBg,         new Vector4(0, 0, 0, 0)); // Glasswork renders the glass backing
        ImGui.PushStyleColor(ImGuiCol.ChildBg,          Rgba(0x0a, 0x14, 0x22, 0.45f));
        ImGui.PushStyleColor(ImGuiCol.FrameBg,          Rgba(0x0d, 0x18, 0x28, 0.60f));
        ImGui.PushStyleColor(ImGuiCol.FrameBgHovered,   Panel);
        ImGui.PushStyleColor(ImGuiCol.FrameBgActive,    Panel);
        ImGui.PushStyleColor(ImGuiCol.TitleBg,          Rgba(0x14, 0x25, 0x39, 0.70f));
        ImGui.PushStyleColor(ImGuiCol.TitleBgActive,    Rgba(0x14, 0x25, 0x39, 0.85f));
        ImGui.PushStyleColor(ImGuiCol.Tab,              Rgba(0x0a, 0x13, 0x20, 0.50f));
        ImGui.PushStyleColor(ImGuiCol.TabActive,        Rgba(0x10, 0x1d, 0x30, 0.85f));
        ImGui.PushStyleColor(ImGuiCol.TabHovered,       Rgba(0x14, 0x25, 0x39, 0.75f));
        ImGui.PushStyleColor(ImGuiCol.Separator,        Line);
        ImGui.PushStyleColor(ImGuiCol.Text,             Fg);
    }

    public static void Pop() => ImGui.PopStyleColor(StackDepth);

    // ── Composite helpers ───────────────────────────────────────────────

    public static void Eyebrow(FontAtlasManager fonts, string label, bool isCobalt = false)
    {
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 22f);
        
        var color = isCobalt ? CobaltBright : Gold;
        var shadowColor = isCobalt ? Rgba(74, 139, 255, 0.7f) : Rgba(201, 162, 39, 0.7f);
        var lineColor = isCobalt ? LineCobalt : LineGold;

        var p = ImGui.GetCursorScreenPos();
        var draw = ImGui.GetWindowDrawList();
        
        // Draw 6x6 diamond at center-left
        float cx = p.X + 3f;
        float cy = p.Y + 6f; // approx center of text
        draw.AddQuadFilled(
            new Vector2(cx, cy - 4f),
            new Vector2(cx + 4f, cy),
            new Vector2(cx, cy + 4f),
            new Vector2(cx - 4f, cy),
            ImGui.GetColorU32(color)
        );
        // We can't do a real shadow easily without multiple quads, but we can fake a glow
        draw.AddQuad(
            new Vector2(cx, cy - 6f),
            new Vector2(cx + 6f, cy),
            new Vector2(cx, cy + 6f),
            new Vector2(cx - 6f, cy),
            ImGui.GetColorU32(shadowColor), 2f
        );

        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + 16f); // gap + diamond size
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 2f);

        using (fonts.Pixel.PushOrNull())
        {
            ImGui.TextColored(color, label.ToUpperInvariant());
        }

        ImGui.SameLine();
        var lineY = ImGui.GetCursorScreenPos().Y + 5f;
        var rightEdge = ImGui.GetWindowPos().X + ImGui.GetWindowWidth();
        
        // Draw trailing line
        draw.AddRectFilledMultiColor(
            new Vector2(ImGui.GetCursorScreenPos().X + 10f, lineY),
            new Vector2(rightEdge, lineY + 1f),
            ImGui.GetColorU32(lineColor),
            ImGui.GetColorU32(Vector4.Zero),
            ImGui.GetColorU32(Vector4.Zero),
            ImGui.GetColorU32(lineColor)
        );

        ImGui.SetCursorPosY(ImGui.GetCursorPosY() + 12f);
    }

    public static void Quip(FontAtlasManager fonts, string text)
    {
        var handle = fonts.CormorantItalic ?? fonts.GaramondItalic;
        using (handle.PushOrNull())
        {
            ImGui.PushStyleColor(ImGuiCol.Text, FgMuted);
            ImGui.TextUnformatted(text);
            ImGui.PopStyleColor();
        }
    }

    public static void Number(FontAtlasManager fonts, string text, Vector4 color)
    {
        using (fonts.JetBrainsMonoBody.PushOrNull())
        {
            ImGui.TextColored(color, text);
        }
    }

    public static void Pill(string text, Vector4 color)
    {
        ImGui.TextColored(color, $"[ {text} ]");
    }

    /// <summary>
    /// Bordered rounded pill matching the gg4 web chips. Inline: advances the
    /// cursor by the pill's own size, so callers can chain SameLine().
    /// </summary>
    public static void PillBox(string text, Vector4 color)
    {
        var draw = ImGui.GetWindowDrawList();
        var pos = ImGui.GetCursorScreenPos();
        var ts = ImGui.CalcTextSize(text);
        const float padX = 8f, padY = 3f;
        var pMax = new Vector2(pos.X + ts.X + padX * 2f, pos.Y + ts.Y + padY * 2f);

        var bg = new Vector4(color.X, color.Y, color.Z, 0.14f);
        var br = new Vector4(color.X, color.Y, color.Z, 0.55f);
        draw.AddRectFilled(pos, pMax, ImGui.GetColorU32(bg), 8f);
        draw.AddRect(pos, pMax, ImGui.GetColorU32(br), 8f);
        draw.AddText(new Vector2(pos.X + padX, pos.Y + padY), ImGui.GetColorU32(color), text);

        ImGui.Dummy(new Vector2(pMax.X - pos.X, pMax.Y - pos.Y));
    }

    /// <summary>
    /// Cobalt/gold toggle switch. Returns true on the frame the value changed.
    /// Advances the cursor by the switch size (inline).
    /// </summary>
    public static bool ToggleSwitch(string id, ref bool value)
    {
        var draw = ImGui.GetWindowDrawList();
        var pos = ImGui.GetCursorScreenPos();
        float h = ImGui.GetFrameHeight() * 0.78f;
        float w = h * 1.9f;
        // BeginDisabled() scales the global alpha; fold it into our raw
        // draw-list colors so a disabled toggle dims like a native widget.
        float a = ImGui.GetStyle().Alpha;

        bool changed = false;
        ImGui.InvisibleButton(id, new Vector2(w, h));
        if (ImGui.IsItemClicked())
        {
            value = !value;
            changed = true;
        }

        Vector4 Dim(Vector4 c, float mul = 1f) => new(c.X, c.Y, c.Z, c.W * mul * a);

        var pMax = new Vector2(pos.X + w, pos.Y + h);
        var track = value ? Dim(Cobalt, 0.90f) : Dim(Sink);
        draw.AddRectFilled(pos, pMax, ImGui.GetColorU32(track), h * 0.5f);
        draw.AddRect(pos, pMax, ImGui.GetColorU32(Dim(value ? CobaltBright : Line)), h * 0.5f);

        float knobR = h * 0.5f - 2.5f;
        float knobX = value ? (pMax.X - knobR - 2.5f) : (pos.X + knobR + 2.5f);
        draw.AddCircleFilled(
            new Vector2(knobX, pos.Y + h * 0.5f), knobR,
            ImGui.GetColorU32(Dim(value ? GoldBright : FgMuted)));

        return changed;
    }

    /// <summary>
    /// gg4 settings row: a toggle switch followed by a label and optional muted
    /// description. Returns true on the frame the value changed. Respects
    /// BeginDisabled(). Pass a unique id (ImGui hidden "##id" convention).
    /// </summary>
    public static bool ToggleRow(FontAtlasManager fonts, string id, string label, string desc, ref bool value)
    {
        ImGui.BeginGroup();
        bool changed = ToggleSwitch(id, ref value);
        ImGui.SameLine(0, 10f);

        ImGui.BeginGroup();
        ImGui.TextColored(Fg, label);
        if (!string.IsNullOrEmpty(desc))
        {
            using (fonts.GaramondBody.PushOrNull())
            {
                ImGui.TextColored(FgMuted, desc);
            }
        }
        ImGui.EndGroup();
        ImGui.EndGroup();
        return changed;
    }

    /// <summary>
    /// Two-line label block: title (Fg) over a muted description. Leaves the
    /// cursor below the block. Caller places any right-side control with
    /// SameLine() before calling, or aligns via SetCursorPos.
    /// </summary>
    public static void TwoLine(FontAtlasManager fonts, string title, string desc)
    {
        ImGui.TextColored(Fg, title);
        using (fonts.GaramondBody.PushOrNull())
        {
            ImGui.TextColored(FgMuted, desc);
        }
    }

    public static void BeginPanel(string id, float height = 0f)
    {
        ImGui.PushStyleColor(ImGuiCol.ChildBg, Panel);
        ImGui.PushStyleColor(ImGuiCol.Border, Line);
        ImGui.PushStyleVar(ImGuiStyleVar.ChildRounding, 11f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(14, 14));
        ImGui.BeginChild(id, new Vector2(0, height), true, ImGuiWindowFlags.NoScrollbar);
    }

    public static void EndPanel()
    {
        ImGui.EndChild();
        ImGui.PopStyleVar(2);
        ImGui.PopStyleColor(2);
    }

    // ── Helpers ─────────────────────────────────────────────────────────

    public static Vector4 Rgb(byte r, byte g, byte b) =>
        new(r / 255f, g / 255f, b / 255f, 1f);

    public static Vector4 Rgba(byte r, byte g, byte b, float a) =>
        new(r / 255f, g / 255f, b / 255f, a);
}
