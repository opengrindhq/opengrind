import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public int minFinalLength(int[] nums) {
        // Largest first, so the least value is always at the end.
        List<Integer> ordered = new ArrayList<>();
        for (int x : nums) ordered.add(x);
        ordered.sort(Collections.reverseOrder());
        List<Integer> values = new ArrayList<>(ordered);
        List<Integer> stuck = new ArrayList<>();
        while (values.size() > 1) {
            int least = values.remove(values.size() - 1);
            // Look for a value the least one doesn't divide. If there is none, this picks the largest value.
            int pick = 0;
            for (int k = 1; k < values.size(); k++) {
                if (values.get(k) % least > values.get(pick) % least) pick = k;
            }
            int other = values.remove(pick);
            // Dividing a multiple by the least value gives zero, so divide the other way round.
            int top = other % least != 0 ? other : least;
            int bottom = other % least != 0 ? least : other;
            int rest = top % bottom;
            if (rest != 0) values.add(rest);
            else stuck.add(rest);
        }
        return values.size() + stuck.size();
    }
}
