import java.util.*;

class RandomizedCollection {
    private final List<Integer> vals = new ArrayList<>();  // every copy, packed with no gaps
    // value -> positions in vals that hold a copy of it. A LinkedHashSet gives its first member in one step.
    private final Map<Integer, Set<Integer>> slots = new HashMap<>();
    private final Random rng = new Random();

    public RandomizedCollection() {
    }

    public boolean insert(int val) {
        Set<Integer> own = slots.computeIfAbsent(val, k -> new LinkedHashSet<>());
        boolean fresh = own.isEmpty();
        own.add(vals.size());
        vals.add(val);
        return fresh;
    }

    public boolean remove(int val) {
        Set<Integer> own = slots.get(val);
        if (own == null) return false;
        int i = own.iterator().next();  // any copy of val will do
        own.remove(i);
        int last = vals.size() - 1;
        if (i != last) {
            // Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            int moved = vals.get(last);
            vals.set(i, moved);
            Set<Integer> other = slots.get(moved);
            other.remove(last);
            other.add(i);
        }
        vals.remove(last);
        if (own.isEmpty()) slots.remove(val);
        return true;
    }

    public int getRandom() {
        int pick = rng.nextInt(vals.size());
        return vals.get(pick);
    }
}
