class Order {
    static final String BUY = "buy";
    static final String SELL = "sell";

    final String id;
    final String side;
    final long price;
    long quantity;
    long filled = 0;
    boolean cancelled = false;

    Order(String id, String side, long price, long quantity) {
        this.id = id;
        this.side = side;
        this.price = price;
        this.quantity = quantity;
    }

    long remaining() {
        return cancelled ? 0 : quantity - filled;
    }

    boolean isBuy() {
        return BUY.equals(side);
    }

    void fill(long amount) {
        filled += amount;
    }

    void cancel() {
        cancelled = true;
    }

    void reduceTo(long remaining) {
        quantity = filled + remaining;
    }

    String status() {
        if (cancelled) {
            return "cancelled";
        }
        if (filled == quantity) {
            return "filled";
        }
        return filled > 0 ? "partial" : "open";
    }
}
