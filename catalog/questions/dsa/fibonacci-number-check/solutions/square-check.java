class Solution {
    public boolean isFibonacci(int n) {
        return isSquare(5L * n * n + 4) || isSquare(5L * n * n - 4);
    }

    private boolean isSquare(long x) {
        if (x < 0) return false;
        long r = (long) Math.sqrt((double) x);
        while (r * r > x) r--;
        while ((r + 1) * (r + 1) <= x) r++;
        return r * r == x;
    }
}
