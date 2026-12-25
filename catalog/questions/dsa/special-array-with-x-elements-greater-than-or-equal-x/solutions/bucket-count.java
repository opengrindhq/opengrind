class Solution {
    public int specialArray(int[] nums) {
        int n = nums.length;
        int[] buckets = new int[n + 1];
        for (int v : nums) {
            int bucket = Math.min(v, n);  // x never goes above n, so a larger value can share the last bucket
            buckets[bucket]++;
        }
        int reached = 0;  // values at least x
        for (int x = n; x >= 0; x--) {
            reached += buckets[x];
            if (reached == x) return x;
        }
        return -1;
    }
}
