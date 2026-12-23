import java.util.*;

class Solution {
    public int countLongestIncreasing(int[] nums) {
        int n = nums.length;
        int best = 0, count = 0;
        for (long mask = 1; mask < (1L << n); mask++) {
            List<Integer> picked = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) picked.add(nums[i]);
            }
            boolean rising = true;
            for (int i = 0; i + 1 < picked.size(); i++) {
                if (picked.get(i) >= picked.get(i + 1)) rising = false;
            }
            if (!rising) continue;
            if (picked.size() > best) {
                best = picked.size();
                count = 1;
            } else if (picked.size() == best) {
                count++;
            }
        }
        return count;
    }
}
