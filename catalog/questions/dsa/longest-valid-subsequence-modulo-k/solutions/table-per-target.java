class Solution {
    public int maximumLength(int[] nums, int k) {
        int best = 0;
        for (int target = 0; target < k; target++) {
            // ends[m]: the longest valid subsequence with this target whose last value leaves remainder m.
            int[] ends = new int[k];
            for (int v : nums) {
                int m = v % k;
                int partner = (((target - m) % k) + k) % k; // the remainder the value before v must leave
                int before = ends[partner]; // 0 when no such value has come yet, so v starts alone
                int length = before + 1;
                int kept = ends[m];
                if (length > kept) ends[m] = length;
            }
            for (int e : ends) best = Math.max(best, e);
        }
        return best;
    }
}
