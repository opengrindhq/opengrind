import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The one place where seats change state, so a seat is never in two places. */
class BoxOffice {
    private final int holdMinutes;
    private final Map<String, Show> shows = new LinkedHashMap<>();
    private final Map<String, Hold> holds = new LinkedHashMap<>();
    private final Map<String, Section> waiting = new HashMap<>();

    BoxOffice(int holdMinutes) {
        this.holdMinutes = holdMinutes;
    }

    boolean addSection(String show, String section, int seats, int priceCents) {
        if (show.isEmpty() || section.isEmpty() || seats < 1 || priceCents < 0) return false;
        Show found = shows.get(show);
        if (found != null && found.sections.containsKey(section)) return false;
        if (found == null) {
            found = new Show(show);
            shows.put(show, found);
        }
        found.sections.put(section, new Section(section, seats, priceCents));
        return true;
    }

    boolean setSale(String show, String kind, long opens, long closes) {
        Show found = shows.get(show);
        if (found == null || opens >= closes) return false;
        if (kind.equals("general")) {
            found.sale = new GeneralSale(opens, closes);
        } else if (kind.equals("presale")) {
            found.sale = new PresaleSale(opens, closes);
        } else {
            return false;
        }
        return true;
    }

    boolean addPresaleFan(String show, String fan) {
        Show found = shows.get(show);
        if (found == null || fan.isEmpty()) return false;
        return found.sale.addFan(fan);
    }

    List<String> hold(String fan, String show, String section, int count, long at) {
        tick(at);
        Section found = eligible(fan, show, section, count, at);
        if (found == null || !found.waitlist.isEmpty() || found.freeCount() < count) return new ArrayList<>();
        Hold made = new Hold(fan, found, found.takeLowest(count), at + holdMinutes);
        holds.put(fan, made);
        return made.names();
    }

    List<String> buy(String fan, long at) {
        tick(at);
        Hold made = holds.remove(fan);
        if (made == null) return new ArrayList<>();
        for (Seat seat : made.seats) {
            seat.state = Seat.SOLD;
        }
        return made.names();
    }

    int release(String fan, long at) {
        tick(at);
        Hold made = holds.remove(fan);
        if (made == null) return 0;
        made.section.free(made.seats);
        serve(made.section, at);
        return made.seats.size();
    }

    List<String> held(String fan, long at) {
        tick(at);
        Hold made = holds.get(fan);
        return made == null ? new ArrayList<>() : made.names();
    }

    int freeSeats(String show, String section, long at) {
        tick(at);
        Section found = find(show, section);
        return found == null ? 0 : found.freeCount();
    }

    long revenue(String show) {
        Show found = shows.get(show);
        return found == null ? 0 : found.revenue();
    }

    int joinWaitlist(String fan, String show, String section, int count, long at) {
        tick(at);
        Section found = eligible(fan, show, section, count, at);
        if (found == null || count > found.seats.size()) return 0;
        if (found.waitlist.isEmpty() && found.freeCount() >= count) return 0;
        found.waitlist.add(new Waiter(fan, count));
        waiting.put(fan, found);
        return found.waitlist.size();
    }

    int waitlistPosition(String fan, long at) {
        tick(at);
        Section found = waiting.get(fan);
        if (found == null) return 0;
        for (int i = 0; i < found.waitlist.size(); i++) {
            if (found.waitlist.get(i).fan.equals(fan)) return i + 1;
        }
        return 0;
    }

    boolean leaveWaitlist(String fan, long at) {
        tick(at);
        Section found = waiting.remove(fan);
        if (found == null) return false;
        found.waitlist.removeIf(w -> w.fan.equals(fan));
        serve(found, at);
        return true;
    }

    private Section find(String show, String section) {
        Show found = shows.get(show);
        return found == null ? null : found.sections.get(section);
    }

    /** The section if this request is well formed and the sale lets the fan in, else null. */
    private Section eligible(String fan, String show, String section, int count, long at) {
        Section found = find(show, section);
        if (fan.isEmpty() || count < 1 || found == null) return null;
        if (holds.containsKey(fan) || waiting.containsKey(fan)) return null;
        return shows.get(show).sale.allows(fan, at) ? found : null;
    }

    /** Gives back the seats of every hold that is over, then serves the lines of the sections that got seats. */
    private void tick(long at) {
        List<Section> touched = new ArrayList<>();
        for (Hold made : new ArrayList<>(holds.values())) {
            if (made.expiresAt <= at) {
                holds.remove(made.fan);
                made.section.free(made.seats);
                if (!touched.contains(made.section)) touched.add(made.section);
            }
        }
        for (Section section : touched) {
            serve(section, at);
        }
    }

    /** Serves the line from the front and stops at the first waiter who does not fit. */
    private void serve(Section section, long at) {
        while (!section.waitlist.isEmpty()) {
            Waiter head = section.waitlist.get(0);
            if (section.freeCount() < head.count) return;
            section.waitlist.remove(0);
            waiting.remove(head.fan);
            holds.put(head.fan, new Hold(head.fan, section, section.takeLowest(head.count), at + holdMinutes));
        }
    }
}
