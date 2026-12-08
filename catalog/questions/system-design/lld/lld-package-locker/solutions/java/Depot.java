import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Holds the parcels: one ticket for each, tying a compartment, a code and a deposit time together. */
class Depot {
    private final Pool pool;
    private final CodeBook codes = new CodeBook();
    /** In the order the parcels were deposited. */
    private final Map<String, Ticket> held = new LinkedHashMap<>();
    private int hold = 0;

    Depot(int small, int medium, int large) {
        pool = new Pool(small, medium, large);
    }

    Ticket deposit(String parcel, String size, long at) {
        if (parcel.isEmpty() || held.containsKey(parcel) || !Compartment.SIZES.contains(size)) {
            return null;
        }
        Compartment compartment = pool.findFree(size);
        if (compartment == null) {
            return null;
        }
        Ticket ticket = new Ticket(parcel, compartment, at);
        compartment.ticket = ticket;
        held.put(parcel, ticket);
        codes.issue(ticket);
        return ticket;
    }

    Ticket pickup(String code, long at) {
        Ticket ticket = codes.lookup(code);
        if (ticket == null || expired(ticket, at)) {
            return null;
        }
        release(ticket);
        return ticket;
    }

    Ticket ticketFor(String code) {
        return codes.lookup(code);
    }

    int freeCount(String size) {
        return pool.freeCount(size);
    }

    void setHold(int minutes) {
        if (minutes >= 1) {
            hold = minutes;
        }
    }

    List<String> collectExpired(long at) {
        List<Ticket> late = new ArrayList<>();
        for (Ticket ticket : held.values()) {
            if (expired(ticket, at)) {
                late.add(ticket);
            }
        }
        List<String> parcels = new ArrayList<>();
        for (Ticket ticket : late) {
            release(ticket);
            parcels.add(ticket.parcel);
        }
        return parcels;
    }

    Ticket reissue(String code, long at) {
        Ticket ticket = codes.lookup(code);
        if (ticket == null || expired(ticket, at)) {
            return null;
        }
        codes.revoke(ticket);
        codes.issue(ticket);
        return ticket;
    }

    private boolean expired(Ticket ticket, long now) {
        return hold > 0 && now - ticket.since > hold;
    }

    private void release(Ticket ticket) {
        ticket.compartment.ticket = null;
        held.remove(ticket.parcel);
        codes.revoke(ticket);
    }
}
