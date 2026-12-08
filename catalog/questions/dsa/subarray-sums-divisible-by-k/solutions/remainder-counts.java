class Solution {
    public int subarraysDivByK(int[] nums, int k) {
        int[] counts = new int[k];
        counts[0] = 1;  // the empty running total, before the first number
        int remainder = 0;
        long total = 0;
        for (int x : nums) {
            remainder = ((remainder + x) % k + k) % k;  // Java keeps the sign, so fix it
            total += counts[remainder];
            counts[remainder]++;
        }
        return (int) total;
    }
}
