class Solution {
    public int closestMultiple(int n, int m) {
        long q = n / m;
        if (n % m < 0) q--;  // / rounds toward zero, so step down for a negative n
        long lo = q * m;
        long hi = lo + m;
        long gapDown = n - lo;
        long gapUp = hi - n;
        if (gapDown <= gapUp) return (int) lo;
        return (int) hi;
    }
}
