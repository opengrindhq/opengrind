import java.util.ArrayList;
import java.util.List;

/** A block of numbered seats with one price, and the line of fans waiting for it. */
class Section {
    final String name;
    final int price;
    final List<Seat> seats = new ArrayList<>();
    final List<Waiter> waitlist = new ArrayList<>();

    Section(String name, int count, int price) {
        this.name = name;
        this.price = price;
        for (int number = 1; number <= count; number++) {
            seats.add(new Seat(name + "-" + number));
        }
    }

    int freeCount() {
        int free = 0;
        for (Seat seat : seats) {
            if (seat.state.equals(Seat.FREE)) free++;
        }
        return free;
    }

    int soldCount() {
        int sold = 0;
        for (Seat seat : seats) {
            if (seat.state.equals(Seat.SOLD)) sold++;
        }
        return sold;
    }

    /** Marks the lowest free seats as held and returns them. */
    List<Seat> takeLowest(int count) {
        List<Seat> taken = new ArrayList<>();
        for (Seat seat : seats) {
            if (taken.size() == count) break;
            if (seat.state.equals(Seat.FREE)) {
                seat.state = Seat.HELD;
                taken.add(seat);
            }
        }
        return taken;
    }

    void free(List<Seat> given) {
        for (Seat seat : given) {
            seat.state = Seat.FREE;
        }
    }
}
