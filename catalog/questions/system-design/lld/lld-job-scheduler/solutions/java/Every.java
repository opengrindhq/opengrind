/** Due at start, then once every interval after it. */
class Every implements Schedule {
    private final long start;
    private final long interval;

    Every(long start, long interval) {
        this.start = start;
        this.interval = interval;
    }

    public boolean valid() {
        return start >= 0 && interval >= 1;
    }

    public long first() {
        return start;
    }

    public long nextAfter(long time) {
        if (time < start) return start;
        return start + ((time - start) / interval + 1) * interval;
    }
}
