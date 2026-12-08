interface DiscountRule {
    /** What a line of qty units costs at this price, in cents. */
    long cost(long price, int qty);
}
