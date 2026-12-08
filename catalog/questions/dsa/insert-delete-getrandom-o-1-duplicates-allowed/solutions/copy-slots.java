import java.util.*;

class RandomizedCollection {
    private final List<Integer> vals = new ArrayList<>();  // every copy, packed with no gaps
    private final Map<Integer, Set<Integer>> slots = new HashMap<>();  // value -> positions in vals holding a copy
    private final Random rng = new Random();

    public RandomizedCollection() {
    }

    public boolean insert(int val) {
        Set<Integer> s = slots.computeIfAbsent(val, k -> new HashSet<>());
        s.add(vals.size());
        vals.add(val);
        return s.size() == 1;
    }

    public boolean remove(int val) {
        Set<Integer> s = slots.get(val);
        if (s == null || s.isEmpty()) return false;
        int i = s.iterator().next();  // any copy of val will do
        s.remove(i);
        int last = vals.size() - 1;
        if (i != last) {
            // Move the last copy into the gap, so the list stays packed, and update where that value's copies sit.
            int moved = vals.get(last);
            vals.set(i, moved);
            Set<Integer> ms = slots.get(moved);
            ms.remove(last);
            ms.add(i);
        }
        vals.remove(vals.size() - 1);
        if (s.isEmpty()) slots.remove(val);
        return true;
    }

    public int getRandom() {
        return vals.get(rng.nextInt(vals.size()));
    }
}
