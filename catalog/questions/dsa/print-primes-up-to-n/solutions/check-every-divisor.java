class Solution {
    public List<Integer> primesUpTo(int n) {
        List<Integer> primes = new ArrayList<>();
        for (int k = 2; k <= n; k++) {
            int d = 2;
            while (d < k && k % d != 0) d++;
            boolean isPrime = d == k;
            if (isPrime) primes.add(k);
        }
        return primes;
    }
}
