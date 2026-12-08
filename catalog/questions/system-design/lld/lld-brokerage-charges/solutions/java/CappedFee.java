/** Another rule's amount, never more than a cap. */
class CappedFee implements FeeRule {
    private final FeeRule inner;
    private final long cap;

    CappedFee(FeeRule inner, long cap) {
        this.inner = inner;
        this.cap = cap;
    }

    public long amount(long value, Breakdown sofar) {
        return Math.min(inner.amount(value, sofar), cap);
    }
}
