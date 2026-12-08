/** In every group of buy plus one units, one is free. */
class BuyGetOne implements DiscountRule {
    private final int buy;

    BuyGetOne(int buy) {
        this.buy = buy;
    }

    @Override
    public long cost(long price, int qty) {
        long free = qty / (buy + 1);
        return price * (qty - free);
    }
}
