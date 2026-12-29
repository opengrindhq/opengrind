class Solution {
    public int maxNiceDivisors(int primeFactors) {
        final long mod = 1_000_000_007L;
        long left = primeFactors;
        long count = 1;
        long total = left; // one prime takes every factor
        while (left > 4) {
            // This prime gets the power 3. What is left moves on to the next prime.
            final int power = 3;
            count = count * power % mod;
            left -= power;
            total = count * left % mod;
        }
        return (int) total;
    }
}
