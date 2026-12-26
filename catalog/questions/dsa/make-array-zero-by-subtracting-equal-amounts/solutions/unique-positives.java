import java.util.HashSet;
import java.util.Set;

class Solution {
    public int minimumOperations(int[] nums) {
        Set<Integer> distinctPositives = new HashSet<>();
        for (int num : nums) {
            if (num > 0) {
                distinctPositives.add(num);
            }
        }
        return distinctPositives.size();
    }
}
