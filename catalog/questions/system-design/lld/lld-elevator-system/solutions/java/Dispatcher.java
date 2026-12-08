import java.util.List;

interface Dispatcher {
    /** The car to send to this floor. */
    Car pick(List<Car> cars, int floor);
}
