import java.util.ArrayList;
import java.util.List;

/** Checks every request, builds the command for it, and hands the command to the history. */
class Editor {
    final Document doc = new Document();
    private final History history = new History();
    private String clipboard = "";

    boolean insert(String text) {
        if (text.isEmpty()) return false;
        write(text);
        return true;
    }

    private void write(String replacement) {
        Selection sel = doc.selection;
        int start = sel == null ? doc.cursor : sel.start;
        int end = sel == null ? doc.cursor : sel.end;
        Command command = new ReplaceRange(start, doc.slice(start, end), replacement);
        history.run(command, doc, new Snapshot(start + replacement.length(), null));
    }

    boolean backspace() {
        if (doc.selection != null) {
            write("");
            return true;
        }
        int at = doc.cursor;
        if (at == 0) return false;
        Command command = new ReplaceRange(at - 1, doc.slice(at - 1, at), "");
        history.run(command, doc, new Snapshot(at - 1, null));
        return true;
    }

    boolean move(int offset) {
        if (offset < 0 || offset > doc.length()) return false;
        doc.cursor = offset;
        doc.selection = null;
        return true;
    }

    boolean select(int start, int end) {
        if (start < 0 || start >= end || end > doc.length()) return false;
        doc.selection = new Selection(start, end);
        doc.cursor = end;
        return true;
    }

    String selected() {
        Selection sel = doc.selection;
        return sel == null ? "" : doc.slice(sel.start, sel.end);
    }

    boolean copy() {
        if (doc.selection == null) return false;
        clipboard = selected();
        return true;
    }

    boolean cut() {
        if (doc.selection == null) return false;
        clipboard = selected();
        write("");
        return true;
    }

    boolean paste() {
        if (clipboard.isEmpty()) return false;
        write(clipboard);
        return true;
    }

    boolean upper() {
        Selection sel = doc.selection;
        if (sel == null) return false;
        String before = selected();
        String after = asciiUpper(before);
        if (before.equals(after)) return false;
        Command command = new ReplaceRange(sel.start, before, after);
        history.run(command, doc, new Snapshot(doc.cursor, sel));
        return true;
    }

    int replaceAll(String find, String replacement) {
        if (find.isEmpty()) return 0;
        String text = doc.text();
        List<Integer> starts = new ArrayList<>();
        int at = text.indexOf(find);
        while (at >= 0) {
            starts.add(at);
            at = text.indexOf(find, at + find.length());
        }
        if (starts.isEmpty()) return 0;
        // Right to left, so every start is still right when its turn comes.
        List<Command> parts = new ArrayList<>();
        for (int k = starts.size() - 1; k >= 0; k--) {
            parts.add(new ReplaceRange(starts.get(k), find, replacement));
        }
        int newLength = text.length() + starts.size() * (replacement.length() - find.length());
        history.run(new Batch(parts), doc, new Snapshot(Math.min(doc.cursor, newLength), null));
        return starts.size();
    }

    boolean undo() {
        return history.undo(doc);
    }

    boolean redo() {
        return history.redo(doc);
    }

    private static String asciiUpper(String s) {
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            out.append(c >= 'a' && c <= 'z' ? (char) (c - 32) : c);
        }
        return out.toString();
    }
}
