import java.util.ArrayList;
import java.util.List;

/** Decides who goes to which table, using the reservations and the waitlist. */
class Host {
    /** Minutes a walk-in is taken to stay. */
    static final int STAY = 90;

    private final Floor floor;
    private final ReservationBook book = new ReservationBook();
    private final Waitlist waitlist = new Waitlist();
    private final TablePicker picker = new SmallestTable();

    Host(Floor floor) {
        this.floor = floor;
    }

    private boolean known(String party) {
        return floor.tableOf(party) != null || waitlist.contains(party) || book.has(party);
    }

    Table seat(String party, int size, long at) {
        if (party.isEmpty() || size < 1 || known(party)) {
            return null;
        }
        List<Table> open = new ArrayList<>();
        for (Table table : floor.allTables()) {
            if (table.party == null && !book.clashes(table, at, at + STAY)) {
                open.add(table);
            }
        }
        Table table = picker.pick(open, size);
        if (table != null) {
            floor.occupy(table, party);
        }
        return table;
    }

    Table leave(String party, long at) {
        Table table = floor.vacate(party);
        if (table == null) {
            return null;
        }
        if (!book.clashes(table, at, at + STAY)) {
            Waiting waiting = waitlist.firstFitting(table.seats);
            if (waiting != null) {
                waitlist.remove(waiting.party);
                floor.occupy(table, waiting.party);
            }
        }
        return table;
    }

    Table reserve(String party, int size, long start, long end) {
        if (party.isEmpty() || size < 1 || end <= start || known(party)) {
            return null;
        }
        List<Table> open = new ArrayList<>();
        for (Table table : floor.allTables()) {
            if (!book.clashes(table, start, end)) {
                open.add(table);
            }
        }
        Table table = picker.pick(open, size);
        if (table != null) {
            book.add(party, size, table, start, end);
        }
        return table;
    }

    boolean cancel(String party) {
        return book.remove(party) != null;
    }

    Table seatReserved(String party, long at) {
        Reservation reservation = book.get(party);
        if (reservation == null || at < reservation.start || at >= reservation.end) {
            return null;
        }
        if (reservation.table.party != null) {
            return null;
        }
        book.remove(party);
        floor.occupy(reservation.table, party);
        return reservation.table;
    }

    int join(String party, int size) {
        if (party.isEmpty() || size < 1 || known(party)) {
            return 0;
        }
        return waitlist.join(party, size);
    }

    List<String> waiting() {
        return waitlist.parties();
    }

    boolean giveUp(String party) {
        return waitlist.remove(party);
    }
}
