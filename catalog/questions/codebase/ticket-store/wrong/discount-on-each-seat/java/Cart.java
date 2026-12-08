import java.util.ArrayList;
import java.util.List;

/** One seat in a cart. */
record Line(Event event, int seat) {}

/** Each buyer's cart: the seats they mean to buy, until they check out. */
class Cart {
    static final int MOST_SEATS = 10; // in one cart, across every event

    final String buyer;
    List<Line> lines = new ArrayList<>(); // in the order they were added

    Cart(String buyer) {
        this.buyer = buyer;
    }

    boolean has(Event event, int seat) {
        for (Line line : lines) {
            if (line.event() == event && line.seat() == seat) return true;
        }
        return false;
    }

    boolean isFull() {
        return lines.size() >= MOST_SEATS;
    }

    void add(Event event, int seat) {
        lines.add(new Line(event, seat));
    }

    /** Takes a seat out of the cart. False if it wasn't in it. */
    boolean remove(Event event, int seat) {
        for (int i = 0; i < lines.size(); i++) {
            Line line = lines.get(i);
            if (line.event() == event && line.seat() == seat) {
                lines.remove(i);
                return true;
            }
        }
        return false;
    }

    boolean isEmpty() {
        return lines.isEmpty();
    }

    void clear() {
        lines = new ArrayList<>();
    }

    /** What the cart page shows the buyer: the seats' prices added up, after the code. */
    int total(DiscountCodes codes, String code) {
        int total = 0;
        for (Line line : lines) total += codes.apply(code, line.event().price);
        return total;
    }
}
