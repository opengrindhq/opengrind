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
            if (w[1] - w[0] >= minutes) return w[0];
        }
        return null;
    }

    /** The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi. */
    static Integer earliest(List<Person> persons, int minutes, int lo, int hi) {
        return firstFit(groupFree(persons, lo, hi), minutes);
    }

    /**
     * The earliest start in [lo, hi) of a meeting of this many minutes, ending by hi, that at least need of the
     * persons can make, each of them free for the whole meeting.
     * A person free from s to e can start the meeting at any minute from s to e - minutes. Those stretches of possible
     * starts never overlap for one person, so counting them across people counts who can make a meeting at that start.
     */
    static Integer earliestQuorum(List<Person> persons, int need, int minutes, int lo, int hi) {
        if (need > persons.size()) return null;
        List<long[]> steps = new ArrayList<>();
        for (Person person : persons) {
            for (int[] w : person.free(lo, hi)) {
                if (w[1] - w[0] >= minutes) {
                    steps.add(new long[] {w[0], 1});
                    steps.add(new long[] {w[1] - minutes + 1, -1});
                }
            }
        }
        steps.sort((x, y) -> x[0] != y[0] ? Long.compare(x[0], y[0]) : Long.compare(x[1], y[1]));
        int count = 0;
        for (long[] step : steps) {
            count += (int) step[1];
            if (count >= need) return (int) step[0];
        }
        return null;
    }}
