import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.List;
import java.util.Map;

/** The shop's backend: the calls its pages make. */
public class TicketStore {
    private final EventCatalog events = new EventCatalog();
    private final DiscountCodes codes = new DiscountCodes();
    private final Orders orders = new Orders(codes);
    private final Map<String, Cart> carts = new HashMap<>();
    private final Holds holds = new Holds();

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
     * Puts one seat in the buyer's cart. False if there is no such seat, it is sold or held by someone else, it is in
     * the cart already, or the cart is full.
     */
    public boolean addToCart(String buyer, String event, int seat) {
        Event found = events.get(event);
        if (found == null || !found.hasSeat(seat) || !found.isFree(seat)) return false;
        if (heldByAnother(buyer, found, seat)) return false;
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
        boolean blocked = false;
        for (Line line : cart.lines) blocked |= heldByAnother(buyer, line.event(), line.seat());
        Order order = blocked ? null : orders.place(cart, code);
        cart.clear();
        if (order == null) return -1;
        for (Line line : order.seats) holds.release(line.event().id, line.seat());
        return order.paid;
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
        if (found == null) return 0;
        int left = 0;
        for (Seat seat : found.seats.values()) {
            if (seat.isFree() && holds.holder(found.id, seat.number) == null) left++;
        }
        return left;
    }

    /** Holds every one of the seats for the buyer for ten minutes, or none of them. */
    public boolean hold(String buyer, String event, List<Integer> seats) {
        Event found = events.get(event);
        if (found == null || seats.isEmpty() || new HashSet<>(seats).size() != seats.size()) return false;
        if (holds.heldBy(buyer, found.id) + seats.size() > Holds.MOST_SEATS_HELD) return false;
        for (int seat : seats) {
            if (!found.hasSeat(seat) || !found.isFree(seat) || holds.holder(found.id, seat) != null) return false;
        }
        holds.hold(buyer, found.id, seats);
        return true;
    }

    /** Moves the shop's clock on by some seconds. */
    public void advance(int seconds) {
        if (seconds > 0) holds.advance(seconds);
    }

    private boolean heldByAnother(String buyer, Event event, int seat) {
        String holder = holds.holder(event.id, seat);
        return holder != null && !holder.equals(buyer);
    }

    private Cart cart(String buyer) {
        return carts.computeIfAbsent(buyer, Cart::new);
    }
}
