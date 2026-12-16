import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Owns the cars and the rule that picks a car for a call. */
class Building {
    private final int floors;
    private final List<Car> cars = new ArrayList<>();
    private final Map<String, Dispatcher> policies = new LinkedHashMap<>();
    private Dispatcher dispatcher;

    Building(int floors, int carCount) {
        this.floors = floors;
        for (int i = 0; i < carCount; i++) {
            cars.add(new Car(i));
        }
        policies.put("nearest", new NearestCar());
        policies.put("least-busy", new LeastBusy());
        dispatcher = policies.get("nearest");
    }

    private Car car(int carId) {
        return carId >= 0 && carId < cars.size() ? cars.get(carId) : null;
    }

    private boolean validFloor(int floor) {
        return floor >= 0 && floor < floors;
    }

    boolean press(int carId, int floor) {
        Car car = car(carId);
        if (car == null || !validFloor(floor)) {
            return false;
        }
        return car.press(floor);
    }

    int request(int floor) {
        if (!validFloor(floor)) {
            return -1;
        }
        Car car = dispatcher.pick(cars, floor);
        car.press(floor);
        return car.id;
    }

    void tick() {
        for (Car car : cars) {
            car.step();
        }
    }

    int floorOf(int carId) {
        Car car = car(carId);
        return car == null ? -1 : car.floor;
    }

    String directionOf(int carId) {
        Car car = car(carId);
        return car == null ? "" : car.direction.value;
    }

    List<Integer> pendingOf(int carId) {
        Car car = car(carId);
        return car == null ? new ArrayList<>() : car.order();
    }

    boolean setPolicy(String name) {
        Dispatcher policy = policies.get(name);
        if (policy == null) {
            return false;
        }
        dispatcher = policy;
        return true;
    }
}
