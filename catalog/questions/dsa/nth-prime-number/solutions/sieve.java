class Solution {
    public int nthPrime(int n) {
        int limit = 110000;
        boolean[] composite = new boolean[limit + 1];
        List<Integer> primes = new ArrayList<>();
        for (int i = 2; i <= limit; i++) {
            if (!composite[i]) {
                primes.add(i);
                for (long j = (long) i * i; j <= limit; j += i) composite[(int) j] = true;
            }
        }
        return primes.get(n - 1);
    }
}
