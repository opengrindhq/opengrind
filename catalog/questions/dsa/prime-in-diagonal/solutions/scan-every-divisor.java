class Solution {
    public int diagonalPrime(int[][] nums) {
        int n = nums.length;
        int best = 0;
        for (int i = 0; i < n; i++) {
            for (int col : new int[] {i, n - 1 - i}) {
                int v = nums[i][col];
                if (v > best && isPrime(v)) best = v;
            }
        }
        return best;
    }

    private boolean isPrime(int v) {
        if (v < 2) return false;
        for (int d = 2; d < v; d++) {
            if (v % d == 0) return false;
        }
        return true;
    }
}
