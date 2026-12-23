class Solution {
    public int nthRoot(int n, int m) {
        long low = 1, high = m;
        while (low <= high) {
            long mid = (low + high) / 2;
            long power = 1;
            for (int times = 1; times <= n && power <= m; times++) power *= mid;
            if (power == m) return (int) mid;
            if (power < m) low = mid + 1;
            else high = mid - 1;
        }
        return -1;
    }
}
