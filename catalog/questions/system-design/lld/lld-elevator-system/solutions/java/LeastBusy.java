import java.util.List;

/** Picks the car with the fewest stops, then the lowest cost, then the lowest id. */
class LeastBusy implements Dispatcher {
    @Override
    public Car pick(List<Car> cars, int floor) {
        Car best = null;
        for (Car car : cars) {
            if (best == null
                    || car.load() < best.load()
                    || (car.load() == best.load() && car.cost(floor) < best.cost(floor))) {
                best = car;
            }
        }
        return best;
    }
}
