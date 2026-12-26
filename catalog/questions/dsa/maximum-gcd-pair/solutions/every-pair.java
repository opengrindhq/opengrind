class Solution {
    public int maxGcdPair(int[] nums) {
        int best = 1;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int g = gcd(nums[i], nums[j]);
                best = Math.max(best, g);
            }
        }
        return best;
    }

    private int gcd(int a, int b) {
        while (b != 0) {
            int left = a % b;
            a = b;
            b = left;
        }
        return a;
    }
}
