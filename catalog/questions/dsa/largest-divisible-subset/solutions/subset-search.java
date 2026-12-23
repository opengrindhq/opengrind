import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] largestDivisibleSubset(int[] nums) {
        int n = nums.length;
        List<Integer> best = new ArrayList<>();
        // Each bit of mask says whether that number is in the subset.
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> combo = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (((mask >> i) & 1) == 1) combo.add(nums[i]);
            }
            if (combo.size() > best.size() && everyPairDivides(combo)) best = combo;
        }
        return best.stream().mapToInt(Integer::intValue).toArray();
    }

    private boolean everyPairDivides(List<Integer> combo) {
        for (int i = 0; i < combo.size(); i++) {
            for (int j = i + 1; j < combo.size(); j++) {
                int a = combo.get(i), b = combo.get(j);
                if (a % b != 0 && b % a != 0) return false;
            }
        }
        return true;
    }
}
