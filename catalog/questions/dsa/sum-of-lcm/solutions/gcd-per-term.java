class Solution {
    public long sumOfLcm(int n) {
        long total = 0;
        for (int i = 1; i <= n; i++) {
            int g = gcd(i, n);
            int rest = n / g;
            long multiple = (long) i * rest;
            total += multiple;
        }
        return total;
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
