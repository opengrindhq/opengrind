/** One move of a task: the old status, the new one, and who made it. */
class Change {
    final String old;
    final String next;
    final String by;

    Change(String old, String next, String by) {
        this.old = old;
        this.next = next;
        this.by = by;
    }

    String line() {
        return old + ">" + next + " by " + by;
    }
}
