/** Replaces the text from start with other text, and remembers what it removed so it can put it back. */
class ReplaceRange implements Command {
    private final int start;
    private final String removed;
    private final String inserted;

    ReplaceRange(int start, String removed, String inserted) {
        this.start = start;
        this.removed = removed;
        this.inserted = inserted;
    }

    @Override
    public void apply(Document doc) {
        doc.replace(start, start + removed.length(), inserted);
    }

    @Override
    public void undo(Document doc) {
        doc.replace(start, start + inserted.length(), removed);
    }
}
