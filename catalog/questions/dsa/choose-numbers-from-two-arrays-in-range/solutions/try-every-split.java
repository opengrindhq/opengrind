class Solution {
    private static final int MOD = 1000000007;
    private int[] nums1, nums2;

    // The good splits that take the choices so far and go on to index i or further.
    private int extend(int i, int diff) {
        if (i == nums1.length) return 0;
        int good = 0;
        for (int change : new int[]{nums1[i], -nums2[i]}) {
            int after = diff + change;  // nums1's side less nums2's side
            if (after == 0) good += 1;
            good = (good + extend(i + 1, after)) % MOD;
        }
        return good;
    }

    public int countBalancedWays(int[] nums1, int[] nums2) {
        this.nums1 = nums1;
        this.nums2 = nums2;
        int total = 0;
        for (int start = 0; start < nums1.length; start++) {
            int found = extend(start, 0);
            int tally = total + found;
            total = tally % MOD;
        }
        return total;
    }
}
