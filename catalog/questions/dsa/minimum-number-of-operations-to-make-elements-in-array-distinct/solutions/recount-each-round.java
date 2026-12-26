import java.util.Arrays;
import java.util.HashSet;
import java.util.Set;

class Solution {
    public int minimumOperations(int[] nums) {
        int steps = 0;
        while (true) {
            // The last step may take fewer than three elements, so never start past the end.
            int from = Math.min(3 * steps, nums.length);
            int[] rest = Arrays.copyOfRange(nums, from, nums.length);
            Set<Integer> different = new HashSet<>();
            for (int value : rest) different.add(value);
            if (different.size() == rest.length) return steps;
            steps++;
        }
    }
}
