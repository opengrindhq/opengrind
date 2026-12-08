/** One part of a bill. It reads the order and the bill so far, and adds at most one line. */
interface PriceRule {
    void apply(Order order, Bill bill);
}
