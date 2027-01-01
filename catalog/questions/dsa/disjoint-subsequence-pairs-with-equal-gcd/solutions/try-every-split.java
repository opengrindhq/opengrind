class Solution {
    private static final int MOD = 1000000007;

    public int subsequencePairCount(int[] nums) {
        int n = nums.length;
        int total = 0;
        // Each position is left out (0), goes to the first side (1) or goes to the second side (2).
        int[] choice = new int[n];
        while (true) {
            int first = 0, second = 0; // the GCD of each side, 0 while the side is empty
            for (int i = 0; i < n; i++) {
                if (choice[i] == 1) first = gcd(first, nums[i]);
                if (choice[i] == 2) second = gcd(second, nums[i]);
            }
            if (first == second && first > 0) total = (total + 1) % MOD;
            // Move to the next split, as a counter does: the last position changes fastest.
            int i = n - 1;
            while (i >= 0 && choice[i] == 2) choice[i--] = 0;
            if (i < 0) return total;
            choice[i]++;
        }
    }

    private static int gcd(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
