/** The same number of cents on every trade. */
class FlatFee implements FeeRule {
    private final long cents;

    FlatFee(long cents) {
        this.cents = cents;
    }

    public long amount(long value, Breakdown sofar) {
        return cents;
    }
}
