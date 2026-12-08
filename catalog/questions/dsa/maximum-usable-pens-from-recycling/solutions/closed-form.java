class Solution {
    public long maxUsablePens(long n, long r, long k, long c) {
        return Math.min(n, (r + n * k) / (c + k));
    }
}
