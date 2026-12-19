import java.util.HashSet;
import java.util.Set;

class Solution {
    public int longestConsecutive(int[] nums) {
        Set<Integer> present = new HashSet<>(); // every value, once
        for (int x : nums) {
            present.add(x);
        }
        int best = 0;
        for (int value : present) {
            int before = value - 1;
            boolean starts = !present.contains(before); // nothing just below: a run starts at value
            if (!starts) {
                continue;
            }
            int length = 1;
            int after = value + 1;
            while (present.contains(after)) {
                length++;
                after++;
            }
            best = Math.max(best, length);
        }
        return best;
    }
}
