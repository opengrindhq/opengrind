/** Takes a percentage off a line, with the discount rounded down to whole cents. */
class PercentOff implements DiscountRule {
    private final int percent;

    PercentOff(int percent) {
        this.percent = percent;
    }

    @Override
    public long cost(long price, int qty) {
        long full = price * qty;
        return full - full * percent / 100;
    }
}
