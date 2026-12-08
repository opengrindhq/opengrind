/** The text, the cursor and the selection. It changes only when told to. */
class Document {
    private final StringBuilder chars = new StringBuilder();
    int cursor = 0;
    Selection selection = null;

    String text() {
        return chars.toString();
    }

    int length() {
        return chars.length();
    }

    String slice(int start, int end) {
        return chars.substring(start, end);
    }

    void replace(int start, int end, String replacement) {
        chars.replace(start, end, replacement);
    }

    String line(int n) {
        String[] lines = chars.toString().split("\n", -1);
        return n < 0 || n >= lines.length ? "" : lines[n];
    }

    int lineCount() {
        return chars.toString().split("\n", -1).length;
    }

    Snapshot snapshot() {
        return new Snapshot(cursor, selection);
    }

    void restore(Snapshot snapshot) {
        cursor = snapshot.cursor;
        selection = snapshot.selection;
    }
}
