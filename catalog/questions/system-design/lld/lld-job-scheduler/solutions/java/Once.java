/** Due one time only. */
class Once implements Schedule {
    private final long at;

    Once(long at) {
        this.at = at;
    }

    public boolean valid() {
        return at >= 0;
    }

    public long first() {
        return at;
    }

    public long nextAfter(long time) {
        return -1;
    }
}
