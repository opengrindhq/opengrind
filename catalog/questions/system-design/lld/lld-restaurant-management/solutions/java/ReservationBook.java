import java.util.LinkedHashMap;
import java.util.Map;

/** Holds the open reservations, one for each party, and says whether a table is booked for a time. */
class ReservationBook {
    private final Map<String, Reservation> reservations = new LinkedHashMap<>();

    boolean clashes(Table table, long start, long end) {
        for (Reservation r : reservations.values()) {
            if (r.table == table && r.start < end && start < r.end) {
                return true;
            }
        }
        return false;
    }

    void add(String party, int size, Table table, long start, long end) {
        reservations.put(party, new Reservation(party, size, table, start, end));
    }

    Reservation get(String party) {
        return reservations.get(party);
    }

    boolean has(String party) {
        return reservations.containsKey(party);
    }

    Reservation remove(String party) {
        return reservations.remove(party);
    }
}
