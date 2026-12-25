class Solution {
    public int nthSuperUglyNumber(int n, int[] primes) {
        long[] ugly = new long[n];
        ugly[0] = 1;
        int size = 1;
        int[] pointer = new int[primes.length];
        long[] offer = new long[primes.length];
        for (int j = 0; j < primes.length; j++) offer[j] = primes[j];
        while (size < n) {
            long value = offer[0];
            for (long product : offer) value = Math.min(value, product);
            ugly[size++] = value;
            // Several primes can offer the same value; each of them moves on, so the value is listed once.
            for (int j = 0; j < primes.length; j++) {
                if (offer[j] == value) {
                    pointer[j]++;
                    offer[j] = ugly[pointer[j]] * primes[j];
                }
            }
        }
        return (int) ugly[n - 1];
    }
}
