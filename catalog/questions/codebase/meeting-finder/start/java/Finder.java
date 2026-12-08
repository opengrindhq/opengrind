import java.util.ArrayList;
import java.util.List;

/** Finding time that suits a whole group. */
final class Finder {
    private Finder() {}

    /** The times in [lo, hi) when every one of the persons is working and not busy, in time order. */
    static List<int[]> groupFree(List<Person> persons, int lo, int hi) {
        List<int[]> free = null;
        for (Person person : persons) {
            List<int[]> theirs = person.free(lo, hi);
            free = free == null ? theirs : Intervals.intersect(free, theirs);
            if (free.isEmpty()) return new ArrayList<>();
        }
        return free == null ? new ArrayList<>() : free;
    }

    /** The start of the first window that has room for a meeting of this many minutes, or null. */
    static Integer firstFit(List<int[]> windows, int minutes) {
        for (int[] w : windows) {
            if (w[1] - w[0] > minutes) return w[0];
        }
        return null;
    }

    /** The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi. */
    static Integer earliest(List<Person> persons, int minutes, int lo, int hi) {
        return firstFit(groupFree(persons, lo, hi), minutes);
    }
}
