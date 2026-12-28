class Solution {
    private List<Integer> primeFactors(int value, List<Integer> primes) {
        List<Integer> found = new ArrayList<>();
        for (int d : primes) {
            if (d * d > value) break;
            if (value % d == 0) {
                found.add(d);
                while (value % d == 0) value /= d;
            }
        }
        // What is left has no factor up to its square root, so it is 1 or a prime.
        if (value > 1) found.add(value);
        return found;
    }

    public int findValidSplit(int[] nums) {
        int n = nums.length;
        // Primes up to 1000 are enough to factor every value up to 10^6.
        List<Integer> primes = new ArrayList<>();
        for (int p = 2; p <= 1000; p++) {
            boolean isPrime = true;
            for (int q = 2; q * q <= p; q++) {
                if (p % q == 0) {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime) primes.add(p);
        }
        // Indexed by the prime itself; -1 means the prime divides no value.
        int[] first = new int[1000001];
        int[] last = new int[1000001];
        Arrays.fill(first, -1);
        Arrays.fill(last, -1);
        for (int i = 0; i < n; i++) {
            List<Integer> factors = primeFactors(nums[i], primes);
            for (int p : factors) {
                if (first[p] < 0) first[p] = i;
                last[p] = i;
            }
        }
        // A prime blocks the cuts from its first position up to, but not including, its last position.
        int[] diff = new int[n + 1];
        for (int prime = 2; prime <= 1000000; prime++) {
            int lo = first[prime], hi = last[prime];
            if (lo < hi) {
                diff[lo]++;
                diff[hi]--;
            }
        }
        int blocked = 0;
        for (int cut = 0; cut < n - 1; cut++) {
            blocked += diff[cut];
            if (blocked == 0) return cut;
        }
        return -1;
    }
}
