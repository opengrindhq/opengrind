import java.util.ArrayList;
import java.util.List;

/** One car: where it is now and every reservation made on it. */
class Car {
    final String plate;
    final String carClass;
    String branch;
    final List<Reservation> bookings = new ArrayList<>();

    Car(String plate, String carClass, String branch) {
        this.plate = plate;
        this.carClass = carClass;
        this.branch = branch;
    }

    boolean isFree(int start, int end) {
        for (Reservation reservation : bookings) {
            if (reservation.active() && reservation.overlaps(start, end)) {
                return false;
            }
        }
        return true;
    }
}
