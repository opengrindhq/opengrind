import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The shop's backend: the calls its pages make. */
public class TicketStore {
    private final EventCatalog events = new EventCatalog();
    private final DiscountCodes codes = new DiscountCodes();
    private final Orders orders = new Orders(codes);
    private final Map<String, Cart> carts = new HashMap<>();

    /** Adds an event with seats numbered from 1, each at price cents. A time that can't be read adds nothing. */
    public void addEvent(String event, String when, int seats, int price) {
        long starts;
        try {
            starts = Dates.parseTime(when);
        } catch (DateException e) {
            return;
        }
        if (seats < 1 || price < 0) return;
        events.add(new Event(event, when.strip(), starts, seats, price));
    }

    /** The ids of the events on one page of a search from day start to day end. */
    public List<String> search(String start, String end, int page, int size) {
        List<Event> found;
        try {
            found = events.between(start, end);
        } catch (DateException e) {
            return new ArrayList<>();
        }
        List<String> ids = new ArrayList<>();
        for (Event event : Paging.pageOf(found, page, size)) ids.add(event.id);
        return ids;
    }

    public void addCode(String code, int percent) {
        codes.add(code, percent);
    }

    /**
     * Puts one seat in the buyer's cart. False if there is no such seat, it is sold, it is in the cart already, or
     * the cart is full.
     */
    public boolean addToCart(String buyer, String event, int seat) {
        Event found = events.get(event);
        if (found == null || !found.hasSeat(seat) || !found.isFree(seat)) return false;
        Cart cart = cart(buyer);
        if (cart.has(found, seat) || cart.isFull()) return false;
        cart.add(found, seat);
        return true;
    }

    /** Takes one seat out of the buyer's cart. False if it wasn't there. */
    public boolean removeFromCart(String buyer, String event, int seat) {
        Event found = events.get(event);
        if (found == null) return false;
        return cart(buyer).remove(found, seat);
    }

    /**
     * Buys the buyer's cart with a discount code, or "" for none. Returns the cents paid, or -1 if nothing was
     * bought. The cart is empty afterwards either way.
     */
    public int checkout(String buyer, String code) {
        Cart cart = cart(buyer);
        Order order = orders.place(cart, code);
        cart.clear();
        return order == null ? -1 : order.paid;
    }

    /** Cancels an order by its number. Returns the cents paid back, or -1 for no such order or one already cancelled. */
    public int cancel(int order) {
        Order cancelled = orders.cancel(order);
        return cancelled == null ? -1 : cancelled.paid;
    }

    /** The numbers of the buyer's orders that haven't been cancelled, oldest first. */
    public List<Integer> orders(String buyer) {
        List<Integer> numbers = new ArrayList<>();
        for (Order order : orders.ofBuyer(buyer)) {
            if (!order.cancelled) numbers.add(order.number);
        }
        return numbers;
    }

    /** How many of the event's seats are still for sale; 0 for an event we don't have. */
    public int seatsLeft(String event) {
        Event found = events.get(event);
        return found == null ? 0 : found.seatsLeft();
    }

    private Cart cart(String buyer) {
        return carts.computeIfAbsent(buyer, Cart::new);
    }
}
