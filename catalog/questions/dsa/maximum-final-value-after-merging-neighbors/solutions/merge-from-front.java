import java.util.ArrayList;
import java.util.List;

class Solution {
    public int maxFinal(int[] values) {
        List<Integer> row = new ArrayList<>();
        for (int value : values) row.add(value);
        while (row.size() > 1) {
            // An inner value at position 2 that adds nothing is taken out. Otherwise it joins position 0.
            int taken = row.size() > 3 && row.get(2) <= 0 ? 2 : 1;
            int joined = row.get(taken - 1) + row.get(taken + 1);
            row.set(taken - 1, joined);
            row.subList(taken, taken + 2).clear();
        }
        return row.get(0);
    }
}
