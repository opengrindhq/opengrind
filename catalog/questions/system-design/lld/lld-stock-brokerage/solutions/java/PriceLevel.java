import java.util.ArrayDeque;

/** The orders waiting at one price, oldest first. */
class PriceLevel {
    final long price;
    private final ArrayDeque<Order> orders = new ArrayDeque<>();

    PriceLevel(long price) {
        this.price = price;
    }

    void add(Order order) {
        orders.addLast(order);
    }

    Order first() {
        return orders.peekFirst();
    }

    void remove(Order order) {
        orders.remove(order);
    }

    long quantity() {
        long total = 0;
        for (Order order : orders) {
            total += order.remaining();
        }
        return total;
    }

    boolean isEmpty() {
        return orders.isEmpty();
    }
}
