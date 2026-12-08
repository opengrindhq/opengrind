class Snapshot {
    final int cursor;
    final Selection selection;

    Snapshot(int cursor, Selection selection) {
        this.cursor = cursor;
        this.selection = selection;
    }
}
