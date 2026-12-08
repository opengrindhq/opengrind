class Solution {
    public boolean isBinaryPalindrome(long n) {
        long rest = n, reversed = 0;
        while (rest > 0) {
            reversed = reversed * 2 + rest % 2;
            rest /= 2;
        }
        return reversed == n;
    }
}
