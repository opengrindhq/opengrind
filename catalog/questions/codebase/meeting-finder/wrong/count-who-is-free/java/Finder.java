import java.util.ArrayList;
import java.util.List;

/** Finding time that suits a whole group, or enough of it. */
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

    /**
     * The earliest start in [lo, hi) of a meeting of this many minutes that every person can make and that ends by hi.
     * It jumps instead of stepping: everyone's next free minute, then the first minute any of them stops being free.
     * Each jump passes at least one busy time or the end of someone's working day.
     */
    static Integer earliest(List<Person> persons, int minutes, int lo, int hi) {
        int t = lo;
        while (t + minutes <= hi) {
            boolean settled = false;
            while (!settled && t + minutes <= hi) {
                settled = true;
                for (Person person : persons) {
                    int moved = person.nextFree(t);
                    if (moved != t) {
                        t = moved;
                        settled = false;
                    }
                }
            }
            if (t + minutes > hi) return null;
            int end = Integer.MAX_VALUE;
            for (Person person : persons) end = Math.min(end, person.freeUntil(t));
            if (end - t >= minutes) return t;
            t = end;
        }
        return null;
    }

    /**
     * The earliest start in [lo, hi) of a meeting of this many minutes, ending by hi, that at least need of the
     * persons can make, each of them free for the whole meeting.
     * A person free from s to e can start the meeting at any minute from s to e - minutes. Those stretches of possible
     * starts never overlap for one person, so counting them across people counts who can make a meeting at that start.
     */
    static Integer earliestQuorum(List<Person> persons, int need, int minutes, int lo, int hi) {
        if (need > persons.size()) return null;
        List<int[]> steps = new ArrayList<>();
        for (Person person : persons) {
            for (int[] w : person.free(lo, hi)) {
                steps.add(new int[] {w[0], 1});
                steps.add(new int[] {w[1], -1});
            }
        }
        steps.sort((x, y) -> x[0] != y[0] ? Integer.compare(x[0], y[0]) : Integer.compare(x[1], y[1]));
        int count = 0, k = 0;
        Integer runStart = null;
        while (k < steps.size()) {
            int time = steps.get(k)[0];
            if (runStart != null && time - runStart >= minutes) return runStart;
            while (k < steps.size() && steps.get(k)[0] == time) count += steps.get(k++)[1];
            if (count >= need) {
                if (runStart == null) runStart = time;
            } else {
                runStart = null;
            }
        }
        return null;
    }
}
