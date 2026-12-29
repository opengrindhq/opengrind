class Solution {
    public int minDivisibleSum(int a, int b) {
        long best = -1;
        for (long newA = a; newA <= Math.max(a, b); newA++) {
            long copies = (b - 1) / newA + 1;
            long reach = copies * newA;
            long x = newA - a;
            long y = reach - b;
            long total = x + y;
            if (best < 0 || total < best) best = total;
        }
        return (int) best;
    }
}
