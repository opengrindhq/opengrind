class Solution {
    private long pow10i(int e) {
        long p = 1;
        for (int i = 0; i < e; i++) p *= 10;
        return p;
    }

    private long reverseDigits(long x) {
        long r = 0;
        while (x > 0) {
            r = r * 10 + x % 10;
            x /= 10;
        }
        return r;
    }

    private boolean isPalindromeInBase(long x, int base) {
        int[] digits = new int[64];
        int len = 0;
        while (x > 0) {
            digits[len++] = (int) (x % base);
            x /= base;
        }
        for (int i = 0, j = len - 1; i < j; i++, j--) {
            if (digits[i] != digits[j]) return false;
        }
        return true;
    }

    public long kMirror(int k, int n) {
        long total = 0;
        int found = 0;
        for (int length = 1;; length++) {
            // A base 10 palindrome is set by its first half; odd lengths share the middle digit.
            int halfLen = (length + 1) / 2;
            long low = pow10i(halfLen - 1), high = pow10i(halfLen);
            for (long half = low; half < high; half++) {
                long pal = (length % 2 == 1) ? half * pow10i(halfLen - 1) + reverseDigits(half / 10)
                                             : half * pow10i(halfLen) + reverseDigits(half);
                if (isPalindromeInBase(pal, k)) {
                    total += pal;
                    if (++found == n) return total;
                }
            }
        }
    }
}
