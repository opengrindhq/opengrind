class Solution {
    public int minDivisibleSum(int a, int b) {
        long top = Math.max(a, b);
        long best = -1;
        long newA = a;
        while (newA <= top) {
            long copies = (b - 1) / newA + 1;
            // the last new a that still needs this many copies
            long last = copies == 1 ? top : Math.min(top, (b - 1) / (copies - 1));
            long reach = copies * newA;
            long x = newA - a;
            long y = reach - b;
            long total = x + y;
            if (best < 0 || total < best) best = total;
            newA = last + 1;
        }
        return (int) best;
    }
}
