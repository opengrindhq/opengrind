class Solution {
    public int primePalindrome(int n) {
        // A palindrome with an even number of digits is a multiple of 11, so 11 is the only prime one.
        for (int prime : new int[] {2, 3, 5, 7, 11}) {
            if (prime >= n) {
                return prime;
            }
        }
        int digits = String.valueOf(n).length();
        if (digits % 2 == 0) {
            digits++;
        }
        while (true) {
            int size = (digits + 1) / 2;
            int low = 1;
            for (int i = 1; i < size; i++) {
                low *= 10;
            }
            for (int half = low; half < low * 10; half++) {
                String text = String.valueOf(half);
                String mirror = new StringBuilder(text.substring(0, text.length() - 1)).reverse().toString();
                long candidate = Long.parseLong(text + mirror);
                if (candidate >= n && isPrime(candidate)) {
                    return (int) candidate;
                }
            }
            digits += 2;
        }
    }

    private boolean isPrime(long x) {
        if (x < 2 || x % 2 == 0) {
            return x == 2;
        }
        for (long d = 3; d * d <= x; d += 2) {
            if (x % d == 0) {
                return false;
            }
        }
        return true;
    }
}
