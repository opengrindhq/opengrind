/** One guarded call that has begun and not yet finished. */
class Call {
    final String name;
    final long startedAt;
    final int epoch;

    Call(String name, long startedAt, int epoch) {
        this.name = name;
        this.startedAt = startedAt;
        this.epoch = epoch;
    }
}
