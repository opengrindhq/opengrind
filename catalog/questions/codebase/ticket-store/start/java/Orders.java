import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** What a checkout bought and what was paid for it. */
class Order {
    final int number;
    final String buyer;
    final List<Line> seats; // as they were in the cart
    final int paid;         // in cents
    boolean cancelled;

    Order(int number, String buyer, List<Line> seats, int paid) {
        this.number = number;
        this.buyer = buyer;
        this.seats = seats;
        this.paid = paid;
    }
}

/** Every order, and cancelling one. */
class Orders {
    private final DiscountCodes codes;
    private final List<Order> placed = new ArrayList<>(); // order n is placed.get(n - 1)
    private final Map<String, List<Order>> byBuyer = new HashMap<>(); // oldest first

    Orders(DiscountCodes codes) {
        this.codes = codes;
    }

    /**
     * Buys every seat in the cart, or none of them. Returns the new order, or null when the cart is empty or one of
     * its seats has been sold since it was added.
     */
    Order place(Cart cart, String code) {
        if (cart.isEmpty()) return null;
        for (Line line : cart.lines) {
            if (!line.event().isFree(line.seat())) return null;
        }
        int subtotal = cart.total(codes, code);
        int paid = codes.apply(code, subtotal);
        Order order = new Order(placed.size() + 1, cart.buyer, new ArrayList<>(cart.lines), paid);
        for (Line line : order.seats) line.event().sell(line.seat(), order.number);
        placed.add(order);
        byBuyer.computeIfAbsent(order.buyer, b -> new ArrayList<>()).add(order);
        return order;
    }

    Order get(int number) {
        return number >= 1 && number <= placed.size() ? placed.get(number - 1) : null;
    }

    List<Order> ofBuyer(String buyer) {
        return byBuyer.getOrDefault(buyer, List.of());
    }

    /** Cancels an order and puts its seats back on sale. Returns the order, or null if there is nothing to cancel. */
    Order cancel(int number) {
        Order order = get(number);
        if (order == null || order.cancelled) return null;
        for (Line line : order.seats) line.event().release(line.seat());
        order.cancelled = true;
        return order;
    }
}
