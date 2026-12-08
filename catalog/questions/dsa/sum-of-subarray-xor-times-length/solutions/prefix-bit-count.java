class Solution {
    public long xorLengthSum(int[] nums) {
        int bits = 10;
        long[][] count = new long[bits][2];
        long[][] indexSum = new long[bits][2];
        for (int b = 0; b < bits; b++) count[b][0] = 1;
        long total = 0;
        int prefix = 0;
        for (int j = 1; j <= nums.length; j++) {
            prefix ^= nums[j - 1];
            for (int b = 0; b < bits; b++) {
                int v = (prefix >> b) & 1;
                int o = 1 - v;
                total += (1L << b) * (j * count[b][o] - indexSum[b][o]);
                count[b][v]++;
                indexSum[b][v] += j;
            }
        }
        return total;
    }
}
