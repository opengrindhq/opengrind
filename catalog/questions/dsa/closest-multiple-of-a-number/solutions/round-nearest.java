class Solution {
    public int closestMultiple(int n, int m) {
        long q = n / m;
        if (n % m < 0) q--;
        long lo = q * m;
        long hi = lo + m;
        if (n - lo <= hi - n) return (int) lo;
        return (int) hi;
    }
}
