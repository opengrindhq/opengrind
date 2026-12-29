import java.util.HashSet;
import java.util.Set;

class Solution {
    public int uniqueXorTriplets(int[] nums) {
        int n = nums.length;
        Set<Integer> seen = new HashSet<>();
        for (int i = 0; i < n; i++) {
            for (int j = i; j < n; j++) {
                int pair = nums[i] ^ nums[j];
                for (int k = j; k < n; k++) {
                    int found = pair ^ nums[k];
                    seen.add(found);
                }
            }
        }
        return seen.size();
    }
}
