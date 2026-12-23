import java.util.*;

class RandomizedCollection {
    private final List<Integer> vals = new ArrayList<>();  // every copy, in one list
    private final Random rng = new Random();

    public RandomizedCollection() {
    }

    public boolean insert(int val) {
        boolean fresh = true;
        for (int i = 0; i < vals.size(); i++) {
            if (vals.get(i) == val) {
                fresh = false;
                break;
            }
        }
        vals.add(val);
        return fresh;
    }

    public boolean remove(int val) {
        for (int i = 0; i < vals.size(); i++) {
            if (vals.get(i) == val) {
                vals.remove(i);  // every copy after it shifts back one place
                return true;
            }
        }
        return false;
    }

    public int getRandom() {
        int pick = rng.nextInt(vals.size());
        return vals.get(pick);
    }
}
