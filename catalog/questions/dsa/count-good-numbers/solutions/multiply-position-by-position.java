class Solution {
    public int countGoodNumbers(long n) {
        long mod = 1_000_000_007L;
        long total = 1;
        for (long i = 0; i < n; i++) {
            long choices = i % 2 == 0 ? 5 : 4;
            total = total * choices % mod;
        }
        return (int) total;
    }
}
