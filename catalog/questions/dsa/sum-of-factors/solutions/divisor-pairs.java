class Solution {
    public int[] sumOfFactors(int[] nums) {
        int[] result = new int[nums.length];
        for (int i = 0; i < nums.length; i++) {
            int x = nums[i];
            int total = 0;
            for (int d = 1; d * d <= x; d++) {
                int remainder = x % d;
                if (remainder == 0) {
                    int partner = x / d;
                    total += d;
                    if (d != partner) total += partner;
                }
            }
            result[i] = total;
        }
        return result;
    }
}
