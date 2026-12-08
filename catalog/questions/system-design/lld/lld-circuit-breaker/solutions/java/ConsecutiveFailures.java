/** Opens after a number of failures in a row. */
class ConsecutiveFailures implements TripRule {
    private final int threshold;
    private int count = 0;

    ConsecutiveFailures(int threshold) {
        this.threshold = Math.max(1, threshold);
    }

    public boolean record(boolean failed) {
        count = failed ? count + 1 : 0;
        return count >= threshold;
    }

    public void reset() {
        count = 0;
    }
}
