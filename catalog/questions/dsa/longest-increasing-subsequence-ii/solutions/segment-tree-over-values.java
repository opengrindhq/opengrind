class Solution {
    public int lengthOfLIS(int[] nums, int k) {
        final int size = 1 << 17;  // leaves cover the values 0 to 131071, enough for 1 to 100000
        int[] tree = new int[2 * size];  // tree[node] is the best length stored in its range of values
        int best = 0;
        for (int v : nums) {
            // Best length ending at a value from v - k up to v - 1 (half-open range [lo, hi)).
            int lo = Math.max(v - k, 0) + size, hi = v + size;
            int found = 0;
            while (lo < hi) {
                if ((lo & 1) == 1) found = Math.max(found, tree[lo++]);
                if ((hi & 1) == 1) found = Math.max(found, tree[--hi]);
                lo >>= 1;
                hi >>= 1;
            }
            int length = found + 1;
            best = Math.max(best, length);
            for (int pos = v + size; pos > 0 && tree[pos] < length; pos >>= 1) tree[pos] = length;
        }
        return best;
    }
}
