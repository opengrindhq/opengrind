class Solution {
    public int largestComponentSize(int[] nums) {
        int limit = 1;
        for (int num : nums) limit = Math.max(limit, num + 1);
        // smallest prime factor of every value up to the limit
        int[] smallest = new int[limit];
        for (int i = 0; i < limit; i++) smallest[i] = i;
        for (int p = 2; (long) p * p < limit; p++) {
            if (smallest[p] == p) {
                for (int m = p * p; m < limit; m += p) {
                    if (smallest[m] == m) smallest[m] = p;
                }
            }
        }

        int[] parent = new int[limit];
        for (int i = 0; i < limit; i++) parent[i] = i;

        // Join each number to each of its primes; numbers sharing a prime meet at that prime.
        for (int num : nums) {
            int x = num;
            while (x > 1) {
                int p = smallest[x];
                int rootNum = find(parent, num), rootP = find(parent, p);
                parent[rootNum] = rootP;
                while (x % p == 0) x /= p;
            }
        }

        int[] counts = new int[limit];
        int best = 1;
        for (int num : nums) {
            int root = find(parent, num);
            counts[root]++;
            best = Math.max(best, counts[root]);
        }
        return best;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
