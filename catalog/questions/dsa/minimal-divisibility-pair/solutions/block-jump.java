class Solution {
    public int minDivisibleSum(int a, int b) {
        long top = Math.max(a, b);
        long best = -1;
        long s = a;
        while (s <= top) {
            long t = (b - 1) / s;
            long end = (t == 0) ? top : Math.min(top, (b - 1) / t);
            long y = (t + 1) * s - b;
            long total = (s - a) + y;
            if (best < 0 || total < best) best = total;
            s = end + 1;
        }
        return (int) best;
    }
}
