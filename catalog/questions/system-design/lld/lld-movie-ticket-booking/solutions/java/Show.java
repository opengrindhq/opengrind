import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** One showing: its seats by name, in row order, and its prices. */
class Show {
    static final String ROWS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    final String name;
    private final Map<String, Seat> seats = new LinkedHashMap<>();
    final PriceList prices = new PriceList();

    Show(String name, int rows, int perRow) {
        this.name = name;
        for (int r = 0; r < rows; r++) {
            String row = String.valueOf(ROWS.charAt(r));
            for (int number = 1; number <= perRow; number++) {
                Seat seat = new Seat(row + number, row);
                seats.put(seat.name, seat);
            }
        }
    }

    Seat seat(String name) {
        return seats.get(name);
    }

    int freeCount(long now) {
        int free = 0;
        for (Seat seat : seats.values()) {
            if (seat.isFree(now)) {
                free++;
            }
        }
        return free;
    }

    boolean setRowKind(String row, String kind) {
        if (kind.isEmpty()) {
            return false;
        }
        boolean found = false;
        for (Seat seat : seats.values()) {
            if (seat.row.equals(row)) {
                seat.kind = kind;
                found = true;
            }
        }
        return found;
    }

    /** The seats with these names, or null if the list is empty or a name is missing or repeated. */
    List<Seat> pick(List<String> names) {
        List<Seat> picked = new ArrayList<>();
        for (String name : names) {
            Seat seat = seats.get(name);
            if (seat == null || picked.contains(seat)) {
                return null;
            }
            picked.add(seat);
        }
        return picked.isEmpty() ? null : picked;
    }
}
