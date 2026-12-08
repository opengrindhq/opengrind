class Limit implements OrderKind {
    @Override
    public void submit(OrderBook book, Order order) {
        book.match(order);
        if (order.remaining() > 0) {
            book.rest(order);
        }
    }
}
