class FillOrKill implements OrderKind {
    @Override
    public void submit(OrderBook book, Order order) {
        if (book.available(order) >= order.remaining()) {
            book.match(order);
        } else {
            order.cancel();
        }
    }
}
