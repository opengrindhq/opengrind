import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Garage {
    /** In the order they are tried: smallest size first, then lowest number. */
    private final List<Spot> spots = new ArrayList<>();
    private final Map<String, Spot> byName = new HashMap<>();
    private final Map<String, Ticket> tickets = new HashMap<>();

    Garage(int small, int medium, int large) {
        addSpots("small", "S", small);
        addSpots("medium", "M", medium);
        addSpots("large", "L", large);
    }

    private void addSpots(String size, String letter, int count) {
        for (int number = 1; number <= count; number++) {
            Spot spot = new Spot(letter + "-" + number, size);
            spots.add(spot);
            byName.put(spot.name, spot);
        }
    }

    Ticket admit(String plate, String size, long at, SpotPicker picker) {
        if (tickets.containsKey(plate) || !Spot.SIZES.contains(size)) {
            return null;
        }
        Spot spot = picker.pick(spots, size);
        if (spot == null) {
            return null;
        }
        spot.taken = true;
        Ticket ticket = new Ticket(plate, spot, at);
        tickets.put(plate, ticket);
        return ticket;
    }

    Ticket release(String plate) {
        Ticket ticket = tickets.remove(plate);
        if (ticket != null) {
            ticket.spot.taken = false;
        }
        return ticket;
    }

    Ticket ticketOf(String plate) {
        return tickets.get(plate);
    }

    int freeCount(String size) {
        int free = 0;
        for (Spot spot : spots) {
            if (spot.size.equals(size) && !spot.taken) {
                free++;
            }
        }
        return free;
    }

    void addCharger(String name) {
        Spot spot = byName.get(name);
        if (spot != null) {
            spot.charger = true;
        }
    }
}
