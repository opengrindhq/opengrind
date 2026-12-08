import java.util.List;

/** The class the tests call. It only passes calls along and turns nothing into each method's answer. */
class SlotBooking {
    private final Schedule schedule = new Schedule();

    public SlotBooking() {
    }

    public boolean addSlot(String slot, int capacity) {
        return schedule.addSlot(slot, capacity);
    }

    public boolean book(String order, String slot) {
        return schedule.book(order, slot);
    }

    public boolean cancel(String order) {
        return schedule.cancel(order);
    }

    public int remaining(String slot) {
        return schedule.remaining(slot);
    }

    public String slotOf(String order) {
        Slot found = schedule.slotOf(order);
        return found == null ? "" : found.id;
    }

    public List<String> bookedOrders(String slot) {
        return schedule.bookedOrders(slot);
    }

    public boolean move(String order, String slot) {
        return schedule.move(order, slot);
    }

    public boolean joinWaitlist(String order, String slot) {
        return schedule.joinWaitlist(order, slot);
    }

    public List<String> waiting(String slot) {
        return schedule.waiting(slot);
    }

    public boolean setCapacity(String slot, int capacity) {
        return schedule.setCapacity(slot, capacity);
    }
}
