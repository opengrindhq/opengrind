/** Charges the same fee to every order that defaults. */
class FlatFee implements FeePolicy {
    private final long cents;

    FlatFee(long cents) {
        this.cents = cents;
    }

    @Override
    public long feeFor(Order order) {
        return cents;
    }
}
