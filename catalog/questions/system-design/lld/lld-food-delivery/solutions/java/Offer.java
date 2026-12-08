/** A discount code: a percent of the items, up to a cap. */
class Offer {
    final String code;
    final int percent;
    final int capCents;

    Offer(String code, int percent, int capCents) {
        this.code = code;
        this.percent = percent;
        this.capCents = capCents;
    }

    long discountOn(long subtotal) {
        return Math.min(subtotal * percent / 100, (long) capCents);
    }
}
