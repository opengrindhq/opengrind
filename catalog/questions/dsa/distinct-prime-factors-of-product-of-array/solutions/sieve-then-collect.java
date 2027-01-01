class Solution {
    public int distinctPrimeFactors(int[] nums) {
        int top = 0;
        for (int v : nums) top = Math.max(top, v);
        // smallest[v] starts as v and becomes the smallest prime factor once a prime marks it.
        int[] smallest = new int[top + 1];
        for (int v = 0; v <= top; v++) smallest[v] = v;
        for (int p = 2; p * p <= top; p++) {
            if (smallest[p] == p) {
                for (int m = p * p; m <= top; m += p) {
                    if (smallest[m] == m) smallest[m] = p;
                }
            }
        }
        Set<Integer> primes = new HashSet<>();
        for (int value : nums) {
            int left = value;
            while (left > 1) {
                int p = smallest[left];
                primes.add(p);
                while (left % p == 0) left /= p;
            }
        }
        return primes.size();
    }
}
