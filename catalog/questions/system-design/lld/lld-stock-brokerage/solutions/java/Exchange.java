import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Exchange {
    private final OrderBook book = new OrderBook();

    public Exchange() {
    }

    public long place(String id, String side, long price, long quantity) {
        return placeTyped(id, side, price, quantity, "limit");
    }

    public long placeTyped(String id, String side, long price, long quantity, String kind) {
        Order order = book.submit(id, side, price, quantity, kind);
        return order == null ? -1 : order.filled;
    }

    public List<String> trades() {
        return book.tradeLines();
    }

    public long bestBid() {
        return book.bestBid();
    }

    public long bestAsk() {
        return book.bestAsk();
    }

    public List<String> depth(String side, int levels) {
        return book.depth(side, levels);
    }

    public boolean cancel(String id) {
        return book.cancel(id);
    }

    public String status(String id) {
        Order order = book.order(id);
        return order == null ? "" : order.status();
    }

    public long remaining(String id) {
        Order order = book.order(id);
        return order == null ? -1 : order.remaining();
    }

    public long filledQty(String id) {
        Order order = book.order(id);
        return order == null ? -1 : order.filled;
    }

    public boolean reduceTo(String id, long quantity) {
        return book.reduceTo(id, quantity);
    }
}
