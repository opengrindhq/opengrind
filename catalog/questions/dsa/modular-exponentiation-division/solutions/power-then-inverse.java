class Solution {
    public int powerThenDivide(int a, int b, int c, int m) {
        if (m == 1) return 0;
        // Repeated squaring: A to the power B, keeping only what is left over after whole Ms.
        long power = 1, base = a % m;
        int n = b;
        while (n > 0) {
            if ((n & 1) == 1) {
                long product = power * base;
                power = product % m;
            }
            long square = base * base;
            base = square % m;
            n >>= 1;
        }
        // Extended Euclid: each count says how many Cs make that length, when whole Ms are free.
        long longer = m, shorter = c % m;
        long longerCount = 0, shorterCount = 1;
        while (shorter != 0) {
            long fits = longer / shorter;
            long rest = longer - fits * shorter;
            long restCount = longerCount - fits * shorterCount;
            longer = shorter;
            longerCount = shorterCount;
            shorter = rest;
            shorterCount = restCount;
        }
        // The last length above 0 is 1. A negative count becomes positive by adding one M.
        long inverse = (longerCount % m + m) % m;
        long undone = power * inverse;
        long answer = undone % m;
        return (int) answer;
    }
}
