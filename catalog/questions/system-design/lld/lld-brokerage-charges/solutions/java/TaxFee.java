import java.util.List;

/** A share of other charges on the same trade, worked out after them. */
class TaxFee implements FeeRule {
    private final long rate;
    private final List<String> on;

    TaxFee(long rate, List<String> on) {
        this.rate = rate;
        this.on = List.copyOf(on);
    }

    public long amount(long value, Breakdown sofar) {
        long base = 0;
        for (String name : on) base += sofar.get(name);
        return PercentFee.share(base, rate);
    }
}
