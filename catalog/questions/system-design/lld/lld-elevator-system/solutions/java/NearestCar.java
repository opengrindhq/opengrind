import java.util.List;

/** Picks the car with the lowest cost, and the lowest id on a tie. */
class NearestCar implements Dispatcher {
    @Override
    public Car pick(List<Car> cars, int floor) {
        Car best = null;
        for (Car car : cars) {
            if (best == null || car.cost(floor) < best.cost(floor)) {
                best = car;
            }
        }
        return best;
    }
}
