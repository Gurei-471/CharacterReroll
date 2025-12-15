using CharacterReroll.Logger;

namespace CharacterReroll.Base;

public abstract class RerollBase(Configuration configuration)
{
    protected readonly Configuration Configuration = configuration;

    public bool Success { get; protected set; } = false;

    public abstract bool HasSetting { get; }
    public virtual void Setting() { }

    public virtual void StartConsoleText() { }

    public virtual void StartLogText(LogWriter writer) { }

    public abstract void Reroll();

    public virtual void End() { }
}
