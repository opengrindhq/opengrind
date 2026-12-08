import java.util.LinkedHashMap;
import java.util.Map;

/** Makes reservations and moves them through their states. */
class Bookings {
    private final Fleet fleet;
    private final Map<String, Reservation> reservations = new LinkedHashMap<>();

    Bookings(Fleet fleet) {
        this.fleet = fleet;
    }

    Reservation reserve(String customer, String carClass, String branch, int start, int end) {
        if (customer.isEmpty()) {
            return null;
        }
        Car car = fleet.firstFree(carClass, branch, start, end);
        if (car == null) {
            return null;
        }
        Reservation reservation = new Reservation("R-" + (reservations.size() + 1), customer, car, branch, start, end);
        car.bookings.add(reservation);
        reservations.put(reservation.id, reservation);
        return reservation;
    }

    Reservation get(String reservationId) {
        return reservations.get(reservationId);
    }

    boolean cancel(String reservationId) {
        Reservation reservation = get(reservationId);
        if (reservation == null || !Reservation.BOOKED.equals(reservation.state)) {
            return false;
        }
        reservation.state = Reservation.CANCELLED;
        return true;
    }

    String pickUp(String reservationId, int day) {
        Reservation reservation = get(reservationId);
        if (reservation == null || !Reservation.BOOKED.equals(reservation.state)) {
            return "";
        }
        if (day < reservation.start || day >= reservation.end || !reservation.car.branch.equals(reservation.branch)) {
            return "";
        }
        reservation.state = Reservation.PICKED;
        return reservation.car.plate;
    }

    boolean returnCar(String reservationId, String branch) {
        Reservation reservation = get(reservationId);
        if (reservation == null || !Reservation.PICKED.equals(reservation.state) || !fleet.knowsBranch(branch)) {
            return false;
        }
        reservation.car.branch = branch;
        reservation.state = Reservation.RETURNED;
        return true;
    }
}
