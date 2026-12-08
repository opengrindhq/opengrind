import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Keeps the riders, gives each waiting order at most one, and takes it back when a rider drops it. */
class Dispatch {
    private final Map<String, Rider> riders = new HashMap<>();
    /** Free riders, the one free longest first. */
    private final List<Rider> free = new ArrayList<>();

    boolean addRider(String name) {
        if (name.isEmpty() || riders.containsKey(name)) return false;
        Rider rider = new Rider(name);
        riders.put(name, rider);
        free.add(rider);
        return true;
    }

    Rider assign(Order order) {
        if (order.rider != null || !order.canTakeRider()) return null;
        Rider chosen = null;
        for (Rider rider : free) {
            if (!order.droppedBy.contains(rider.name)) {
                chosen = rider;
                break;
            }
        }
        if (chosen == null) return null;
        free.remove(chosen);
        chosen.order = order;
        order.rider = chosen;
        return chosen;
    }

    boolean pickUp(Order order) {
        return order.rider != null && order.move("pick_up");
    }

    boolean deliver(Order order) {
        if (!order.move("deliver")) return false;
        order.rider.order = null;
        free.add(order.rider);
        return true;
    }

    Rider drop(Order order) {
        Rider rider = order.rider;
        if (rider == null || !order.canTakeRider()) return null;
        order.droppedBy.add(rider.name);
        order.rider = null;
        rider.order = null;
        free.add(rider);
        return assign(order);
    }

    List<String> freeNames() {
        List<String> names = new ArrayList<>();
        for (Rider rider : free) {
            names.add(rider.name);
        }
        return names;
    }
}
