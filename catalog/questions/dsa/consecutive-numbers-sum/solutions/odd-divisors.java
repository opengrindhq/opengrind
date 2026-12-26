class Solution {
    public int consecutiveNumbersSum(int n) {
        // Take every 2 out; the 2s do not change the count.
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
