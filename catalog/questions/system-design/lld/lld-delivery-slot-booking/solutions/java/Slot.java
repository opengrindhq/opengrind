import java.util.ArrayList;
import java.util.List;

/** One delivery slot: its capacity, its booked orders and its queue. It checks for room and takes a place in one step. */
class Slot {
    final String id;
    private int capacity;
    private final List<String> orders = new ArrayList<>();
    final Waitlist waitlist = new Waitlist();

    Slot(String id, int capacity) {
        this.id = id;
        this.capacity = capacity;
    }

    int remaining() {
        return Math.max(0, capacity - orders.size());
    }

    boolean take(String order) {
        if (remaining() <= 0) {
            return false;
        }
        orders.add(order);
        return true;
    }

    boolean release(String order) {
        return orders.remove(order);
    }

    void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    List<String> ordersCopy() {
        return new ArrayList<>(orders);
    }
}
