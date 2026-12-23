import java.util.HashSet;
import java.util.Set;

class Solution {
    public int findKthPositive(int[] arr, int k) {
        Set<Integer> present = new HashSet<>();
        for (int value : arr) {
            present.add(value);
        }
        int candidate = 0, missing = 0;
        while (true) {
            candidate++;
            if (!present.contains(candidate)) {
                missing++;
                if (missing == k) {
                    return candidate;
                }
            }
        }
    }
}
