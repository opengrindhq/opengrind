class Solution {
    public boolean isBinaryPalindrome(long n) {
        long rest = n, backwards = 0;
        while (rest > 0) {
            long bit = rest % 2;
            backwards = backwards * 2 + bit;
            rest /= 2;
        }
        return backwards == n;
    }
}
