import java.util.ArrayList;
import java.util.List;

/** The parties waiting for a table, first in line first. */
class Waitlist {
    private final List<Waiting> entries = new ArrayList<>();

    int join(String party, int size) {
        entries.add(new Waiting(party, size));
        return entries.size();
    }

    boolean contains(String party) {
        for (Waiting w : entries) {
            if (w.party.equals(party)) {
                return true;
            }
        }
        return false;
    }

    boolean remove(String party) {
        for (Waiting w : entries) {
            if (w.party.equals(party)) {
                entries.remove(w);
                return true;
            }
        }
        return false;
    }

    List<String> parties() {
        List<String> names = new ArrayList<>();
        for (Waiting w : entries) {
            names.add(w.party);
        }
        return names;
    }

    Waiting firstFitting(int seats) {
        for (Waiting w : entries) {
            if (w.size <= seats) {
                return w;
            }
        }
        return null;
    }
}
