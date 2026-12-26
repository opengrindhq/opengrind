class Solution {
    public int diagonalPrime(int[][] nums) {
        int n = nums.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            int mirror = n - 1 - i;
            int a = nums[i][i];
            int b = nums[i][mirror];
            if (a > best && isPrime(a)) best = a;
            if (b > best && isPrime(b)) best = b;
        }
        return best;
    }

    private boolean isPrime(int v) {
        if (v < 2) return false;
        for (int d = 2; d * d <= v; d++) {
            if (v % d == 0) return false;
        }
        return true;
    }
}
