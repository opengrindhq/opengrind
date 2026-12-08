class Solution {
    public int consecutiveNumbersSum(int n) {
        // The factors of two do not change the count, so take them out.
        while (n % 2 == 0) {
            n /= 2;
        }
        // Count the divisors of what is left, using each prime's exponent.
        int count = 1;
        for (int p = 3; (long) p * p <= n; p += 2) {
            int exponent = 0;
            while (n % p == 0) {
                n /= p;
                exponent++;
            }
            count *= exponent + 1;
        }
        if (n > 1) {
            count *= 2;
        }
        return count;
    }
}
