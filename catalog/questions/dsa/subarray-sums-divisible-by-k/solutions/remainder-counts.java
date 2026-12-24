class Solution {
    public int subarraysDivByK(int[] nums, int k) {
        int[] seen = new int[k];  // seen[r]: how many running totals so far left remainder r
        seen[0] = 1;              // the empty running total, before the first number
        int remainder = 0;
        int count = 0;
        for (int x : nums) {
            int carried = remainder + x;
            remainder = (carried % k + k) % k;  // Java keeps the sign, so fix it
            int found = seen[remainder];
            count += found;
            seen[remainder]++;
        }
        return count;
    }
}
