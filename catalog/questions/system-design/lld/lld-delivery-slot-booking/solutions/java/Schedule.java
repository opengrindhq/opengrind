import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the slots and knows where each order is placed or waiting. */
class Schedule {
    private final Map<String, Slot> slots = new LinkedHashMap<>();
    private final Map<String, Slot> placed = new LinkedHashMap<>();
    private final Map<String, Slot> waitingAt = new LinkedHashMap<>();

    boolean addSlot(String slotId, int capacity) {
        if (slotId.isEmpty() || capacity < 0 || slots.containsKey(slotId)) {
            return false;
        }
        slots.put(slotId, new Slot(slotId, capacity));
        return true;
    }

    boolean book(String order, String slotId) {
        Slot slot = slots.get(slotId);
        if (order.isEmpty() || slot == null || busy(order)) {
            return false;
        }
        if (!slot.take(order)) {
            return false;
        }
        placed.put(order, slot);
        return true;
    }

    boolean cancel(String order) {
        Slot slot = placed.remove(order);
        if (slot != null) {
            slot.release(order);
            promote(slot);
            return true;
        }
        Slot waiting = waitingAt.remove(order);
        if (waiting != null) {
            waiting.waitlist.remove(order);
            return true;
        }
        return false;
    }

    boolean move(String order, String slotId) {
        Slot origin = placed.get(order);
        Slot target = slots.get(slotId);
        if (origin == null || target == null || origin == target) {
            return false;
        }
        if (!target.take(order)) {
            return false;
        }
        origin.release(order);
        placed.put(order, target);
        promote(origin);
        return true;
    }

    boolean joinWaitlist(String order, String slotId) {
        Slot slot = slots.get(slotId);
        if (order.isEmpty() || slot == null || busy(order) || slot.remaining() > 0) {
            return false;
        }
        slot.waitlist.add(order);
        waitingAt.put(order, slot);
        return true;
    }

    boolean setCapacity(String slotId, int capacity) {
        Slot slot = slots.get(slotId);
        if (slot == null || capacity < 0) {
            return false;
        }
        slot.setCapacity(capacity);
        promote(slot);
        return true;
    }

    int remaining(String slotId) {
        Slot slot = slots.get(slotId);
        return slot == null ? 0 : slot.remaining();
    }

    Slot slotOf(String order) {
        return placed.get(order);
    }

    List<String> bookedOrders(String slotId) {
        Slot slot = slots.get(slotId);
        return slot == null ? new ArrayList<>() : slot.ordersCopy();
    }

    List<String> waiting(String slotId) {
        Slot slot = slots.get(slotId);
        return slot == null ? new ArrayList<>() : slot.waitlist.names();
    }

    private boolean busy(String order) {
        return placed.containsKey(order) || waitingAt.containsKey(order);
    }

    private void promote(Slot slot) {
        while (slot.remaining() > 0) {
            String next = slot.waitlist.poll();
            if (next == null) {
                break;
            }
            slot.take(next);
            waitingAt.remove(next);
            placed.put(next, slot);
        }
    }
}
