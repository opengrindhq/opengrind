/** What happens to an order once it is placed. */
interface OrderKind {
    void submit(OrderBook book, Order order);
}
