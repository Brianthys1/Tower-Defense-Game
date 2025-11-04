using System.Collections.Generic;

public class CommandHistory<Tcontext>
{
    public Stack<ICommand<Tcontext>> UndoStack { get; private set; }
    public Stack<ICommand<Tcontext>> RedoStack { get; private set; }
    public CommandHistory()
    {
        UndoStack = new Stack<ICommand<Tcontext>>();
        RedoStack = new Stack<ICommand<Tcontext>>();
    }
    public void ExecuteCommand(ICommand<Tcontext> command, Tcontext context)
    {

        UndoStack.Push(command);
        command.Execute(context);
        RedoStack.Clear();
    }

    public void Undo(ICommand<Tcontext> command, Tcontext context)
    {
        if (UndoStack.Count == 0) return;
        command = UndoStack.Pop();
        command.Undo(context);
        RedoStack.Push(command);
    }

    public void Redo(ICommand<Tcontext> command, Tcontext context)
    {
        if (RedoStack.Count == 0) return;
        command = RedoStack.Pop();
        command.Execute(context);
        UndoStack.Push(command);

    }
}
