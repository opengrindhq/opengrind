/** A share of the trade's value, in parts per million, rounded to the nearest cent. */
class PercentFee implements FeeRule {
    static final long MILLION = 1_000_000;
    private final long rate;

    PercentFee(long rate) {
        this.rate = rate;
    }

    public long amount(long value, Breakdown sofar) {
        return share(value, rate);
    }

    /** base times rate per million, rounded to the nearest cent with halves going up. */
    static long share(long base, long rate) {
        return (base * rate + MILLION / 2) / MILLION;
    }
}
