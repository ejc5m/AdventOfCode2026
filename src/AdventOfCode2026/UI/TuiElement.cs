using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.UI;

public abstract class TuiElement
{
    public abstract Rect Bounds { get; protected set; }
    public bool Dirty { get; protected set; } = true;


    public void Invalidate() => Dirty = true;

    public void RenderIfDirty(StringBuilder sb)
    {
        if (!Dirty || Bounds.Width <= 0 || Bounds.Height <= 0) return;
        Render(sb);
        Dirty = false;
    }
    public abstract void HandleKey(ConsoleKeyInfo key);
    public abstract void Update(TimeSpan deltaTime);
    public abstract void Render(StringBuilder sb);
}
