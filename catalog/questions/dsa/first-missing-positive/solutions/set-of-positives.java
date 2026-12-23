import java.util.HashSet;
import java.util.Set;

class Solution {
    public int firstMissingPositive(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        for (int x : nums) {
            if (x > 0) {
                seen.add(x);
            }
        }
        // One of 1 to n + 1 is always missing, so this loop always returns.
        for (int answer = 1; ; answer++) {
            boolean found = seen.contains(answer);
            if (!found) {
                return answer;
            }
        }
    }
}
