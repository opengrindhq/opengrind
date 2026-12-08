/** One waiting thread, with the item a producer holds and the time it gives up. */
class Waiter {
    static final long NO_DEADLINE = -1;

    final String thread;
    final String item;
    final long seq;
    final long deadline;

    Waiter(String thread, String item, long seq, long deadline) {
        this.thread = thread;
        this.item = item;
        this.seq = seq;
        this.deadline = deadline;
    }
}
