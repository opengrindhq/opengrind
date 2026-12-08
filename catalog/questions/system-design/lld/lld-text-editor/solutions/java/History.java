import java.util.ArrayList;
import java.util.List;

/** Runs commands and keeps the steps that can be undone or redone, with the state around each one. */
class History {
    private final List<Entry> undoStack = new ArrayList<>();
    private final List<Entry> redoStack = new ArrayList<>();

    void run(Command command, Document doc, Snapshot after) {
        Snapshot before = doc.snapshot();
        command.apply(doc);
        doc.restore(after);
        undoStack.add(new Entry(command, before, after));
        redoStack.clear();
    }

    boolean undo(Document doc) {
        if (undoStack.isEmpty()) return false;
        Entry entry = undoStack.remove(undoStack.size() - 1);
        entry.command.undo(doc);
        doc.restore(entry.before);
        redoStack.add(entry);
        return true;
    }

    boolean redo(Document doc) {
        if (redoStack.isEmpty()) return false;
        Entry entry = redoStack.remove(redoStack.size() - 1);
        entry.command.apply(doc);
        doc.restore(entry.after);
        undoStack.add(entry);
        return true;
    }
}
