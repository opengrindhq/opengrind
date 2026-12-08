import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.TreeMap;

/** All the cars, and the branches that have had one. */
class Fleet {
    private final Map<String, Car> cars = new TreeMap<>();
    private final Set<String> branches = new HashSet<>();

    boolean add(String plate, String carClass, String branch) {
        if (plate.isEmpty() || carClass.isEmpty() || branch.isEmpty() || cars.containsKey(plate)) {
            return false;
        }
        cars.put(plate, new Car(plate, carClass, branch));
        branches.add(branch);
        return true;
    }

    /** The free cars at this branch now, lowest plate first. */
    List<Car> freeCars(String carClass, String branch, int start, int end) {
        List<Car> found = new ArrayList<>();
        if (start < 0 || end <= start) {
            return found;
        }
        for (Car car : cars.values()) {
            if (car.carClass.equals(carClass) && car.branch.equals(branch) && car.isFree(start, end)) {
                found.add(car);
            }
        }
        return found;
    }

    Car firstFree(String carClass, String branch, int start, int end) {
        List<Car> found = freeCars(carClass, branch, start, end);
        return found.isEmpty() ? null : found.get(0);
    }

    boolean knowsBranch(String branch) {
        return branches.contains(branch);
    }

    String locationOf(String plate) {
        Car car = cars.get(plate);
        return car == null ? "" : car.branch;
    }
}
