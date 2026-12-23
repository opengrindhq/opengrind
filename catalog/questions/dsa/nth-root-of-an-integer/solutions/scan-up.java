class Solution {
    public int nthRoot(int n, int m) {
        long x = 1;
        while (true) {
            long power = 1;
            for (int times = 1; times <= n; times++) power *= x;
            if (power == m) return (int) x;
            if (power > m) return -1;
            x++;
        }
    }
}
