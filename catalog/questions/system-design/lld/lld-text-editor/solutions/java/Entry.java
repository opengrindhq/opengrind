class Entry {
    final Command command;
    final Snapshot before;
    final Snapshot after;

    Entry(Command command, Snapshot before, Snapshot after) {
        this.command = command;
        this.before = before;
        this.after = after;
    }
}
