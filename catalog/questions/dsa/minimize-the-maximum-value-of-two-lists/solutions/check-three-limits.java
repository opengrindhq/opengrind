class Solution {
    public int minimizeSet(int divisor1, int divisor2, int uniqueCnt1, int uniqueCnt2) {
        long d1 = divisor1, d2 = divisor2;
        long c1 = uniqueCnt1, c2 = uniqueCnt2;
        long lcm = d1 / gcd(d1, d2) * d2;
        long lo = 1, hi = 2 * (c1 + c2);
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            boolean feasible = mid - mid / d1 >= c1 && mid - mid / d2 >= c2 && mid - mid / lcm >= c1 + c2;
            if (feasible) hi = mid;
            else lo = mid + 1;
        }
        return (int) lo;
    }

    private long gcd(long a, long b) {
        while (b != 0) {
            long t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
}
