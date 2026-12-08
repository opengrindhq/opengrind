import java.util.ArrayList;
import java.util.List;
import java.util.TreeSet;

/** One car: where it is, which way it goes and the floors it still has to stop at. */
class Car {
    static final String UP = "up";
    static final String DOWN = "down";
    static final String IDLE = "idle";

    final int id;
    int floor = 0;
    String direction = IDLE;
    private final TreeSet<Integer> stops = new TreeSet<>();

    Car(int id) {
        this.id = id;
    }

    boolean press(int target) {
        if (target == floor) {
            return false;
        }
        stops.add(target);
        if (direction.equals(IDLE)) {
            direction = target > floor ? UP : DOWN;
        }
        return true;
    }

    void step() {
        if (stops.isEmpty()) {
            return;
        }
        floor += direction.equals(UP) ? 1 : -1;
        stops.remove(floor);
        settle();
    }

    private void settle() {
        if (stops.isEmpty()) {
            direction = IDLE;
            return;
        }
        boolean ahead = direction.equals(UP) ? stops.last() > floor : stops.first() < floor;
        if (!ahead) {
            direction = direction.equals(UP) ? DOWN : UP;
        }
    }

    List<Integer> order() {
        List<Integer> list = new ArrayList<>();
        if (direction.equals(UP)) {
            list.addAll(stops.tailSet(floor, false));
            list.addAll(stops.headSet(floor, false).descendingSet());
        } else if (direction.equals(DOWN)) {
            list.addAll(stops.headSet(floor, false).descendingSet());
            list.addAll(stops.tailSet(floor, false));
        }
        return list;
    }

    int cost(int target) {
        if (target == floor) {
            return 0;
        }
        if (direction.equals(IDLE)) {
            return Math.abs(target - floor);
        }
        boolean ahead = direction.equals(UP) ? target > floor : target < floor;
        if (ahead) {
            return Math.abs(target - floor);
        }
        int far = direction.equals(UP) ? stops.last() : stops.first();
        return Math.abs(far - floor) + Math.abs(far - target);
    }

    int load() {
        return stops.size();
    }
}
