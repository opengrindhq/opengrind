import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** The notes in the machine, by value, and the largest-first plan that pays an amount from them. */
class CashBox {
    private final TreeMap<Integer, Integer> notes = new TreeMap<>(Comparator.reverseOrder());

    boolean load(int note, int count) {
        if (note <= 0 || count <= 0) {
            return false;
        }
        notes.merge(note, count, Integer::sum);
        return true;
    }

    long total() {
        long sum = 0;
        for (Map.Entry<Integer, Integer> entry : notes.entrySet()) {
            sum += (long) entry.getKey() * entry.getValue();
        }
        return sum;
    }

    /** Largest value first, as many of each as fit; null if the amount can't be made that way. */
    List<List<Integer>> plan(long amount) {
        List<List<Integer>> plan = new ArrayList<>();
        long left = amount;
        for (Map.Entry<Integer, Integer> entry : notes.entrySet()) {
            int note = entry.getKey();
            int use = (int) Math.min((long) entry.getValue(), left / note);
            if (use > 0) {
                plan.add(List.of(note, use));
                left -= (long) use * note;
            }
        }
        return left == 0 ? plan : null;
    }

    void take(List<List<Integer>> plan) {
        for (List<Integer> step : plan) {
            int note = step.get(0);
            int left = notes.get(note) - step.get(1);
            if (left == 0) {
                notes.remove(note);
            } else {
                notes.put(note, left);
            }
        }
    }
}
