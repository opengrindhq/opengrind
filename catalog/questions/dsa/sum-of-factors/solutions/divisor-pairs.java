class Solution {
    public int[] sumOfFactors(int[] nums) {
        int[] result = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            int total = 0;
            for (int d = 1; d * d <= x; d++) {
                if (x % d == 0) {
                    total += d;
                    if (d != x / d) total += x / d;
                }
            }
            result[i] = total;
        }
        return result;
    }
}
