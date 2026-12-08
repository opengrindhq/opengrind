import java.util.HashSet;
import java.util.Set;

class Solution {
    public int minimumOperations(int[] nums) {
        Set<Integer> uniquePositives = new HashSet<>();
        for (int x : nums) {
            if (x > 0) {
                uniquePositives.add(x);
            }
        }
        return uniquePositives.size();
    }
}
