import java.util.ArrayList;
import java.util.List;
import java.util.TreeSet;

/** One car: where it is, which way it goes and the floors it still has to stop at. */
class Car {
    final int id;
    int floor = 0;
    Direction direction = Direction.IDLE;
    private final TreeSet<Integer> stops = new TreeSet<>();

    Car(int id) {
        this.id = id;
    }

    boolean press(int target) {
        if (target == floor) {
            return false;
        }
        stops.add(target);
        if (direction == Direction.IDLE) {
            direction = target > floor ? Direction.UP : Direction.DOWN;
        }
        return true;
    }

    void step() {
        if (stops.isEmpty()) {
            return;
        }
        floor += direction == Direction.UP ? 1 : -1;
        stops.remove(floor);
        settle();
    }

    private void settle() {
        if (stops.isEmpty()) {
            direction = Direction.IDLE;
            return;
        }
        boolean ahead = direction == Direction.UP ? stops.last() > floor : stops.first() < floor;
        if (!ahead) {
            direction = direction == Direction.UP ? Direction.DOWN : Direction.UP;
        }
    }

    List<Integer> order() {
        List<Integer> list = new ArrayList<>();
        if (direction == Direction.UP) {
            list.addAll(stops.tailSet(floor, false));
            list.addAll(stops.headSet(floor, false).descendingSet());
        } else if (direction == Direction.DOWN) {
            list.addAll(stops.headSet(floor, false).descendingSet());
            list.addAll(stops.tailSet(floor, false));
        }
        return list;
    }

    int cost(int target) {
        if (target == floor) {
            return 0;
        }
        if (direction == Direction.IDLE) {
            return Math.abs(target - floor);
        }
        boolean ahead = direction == Direction.UP ? target > floor : target < floor;
        if (ahead) {
            return Math.abs(target - floor);
        }
        int far = direction == Direction.UP ? stops.last() : stops.first();
        return Math.abs(far - floor) + Math.abs(far - target);
    }

    int load() {
        return stops.size();
    }
}
