class Solution {
    public int largestPalindrome(int n) {
        if (n == 1) return 9;  // one-digit factors give products up to 81, and 9 is the largest palindrome among them
        long hi = 1;
        for (int i = 0; i < n; i++) hi *= 10;
        hi -= 1;
        long lo = hi / 10 + 1;
        for (long half = hi; half >= lo; half--) {
            String s = Long.toString(half);
            long p = Long.parseLong(s + new StringBuilder(s).reverse());
            // One less than the square root, so rounding can never skip a factor.
            long low = Math.max((long) Math.sqrt((double) p) - 1, (p + hi - 1) / hi);
            for (long d = hi; d >= low; d--) {
                if (p % d == 0) return (int) (p % 1337);
            }
        }
        return -1;
    }
}
