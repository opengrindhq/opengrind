class Solution {
    public int minOperations(int[] nums, int target) {
        long total = 0;
        for (int v : nums) total += v;
        if (total < target) return -1;
        long t = target;
        long[] count = new long[65];
        for (int v : nums) count[Integer.numberOfTrailingZeros(v)]++;
        int ops = 0;
        for (int bit = 0; bit < 63; bit++) {
            if (((t >> bit) & 1L) == 1L) {
                if (count[bit] == 0) {
                    int higher = bit + 1;
                    while (higher < 64 && count[higher] == 0) higher++;
                    if (higher == 64) return -1;
                    ops += higher - bit;
                    count[higher]--;
                    for (int k = bit + 1; k < higher; k++) count[k]++;
                    count[bit] += 2;
                }
                count[bit]--;
            }
            count[bit + 1] += count[bit] / 2;
        }
        return ops;
    }
}
