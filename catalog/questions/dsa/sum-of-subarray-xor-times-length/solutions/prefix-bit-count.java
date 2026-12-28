class Solution {
    public long xorLengthSum(int[] nums) {
        int bits = 10;  // values go up to 1000, which needs ten bits
        // Cut 0 comes before every value and holds 0, so each bit has seen one 0, at cut 0.
        long[][] count = new long[bits][2];
        long[][] indexSum = new long[bits][2];
        for (int b = 0; b < bits; b++) count[b][0] = 1;
        int prefix = 0;
        long total = 0;
        for (int j = 1; j <= nums.length; j++) {
            prefix ^= nums[j - 1];
            for (int b = 0; b < bits; b++) {
                int v = (prefix >> b) & 1;
                int o = 1 - v;
                long starts = count[b][o];
                if (starts > 0) {
                    long startSum = indexSum[b][o];
                    long lengths = starts * j - startSum;
                    long worth = 1L << b;
                    long added = lengths * worth;
                    total += added;
                }
                count[b][v]++;
                indexSum[b][v] += j;
            }
        }
        return total;
    }
}
