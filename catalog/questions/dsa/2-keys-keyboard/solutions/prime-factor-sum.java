class Solution {
    public int minSteps(int n) {
        int total = 0;
        for (int d = 2; (long) d * d <= n; d++) {
            while (n % d == 0) {
                total += d;
                n /= d;
            }
        }
        if (n > 1) total += n;
        return total;
    }
}
