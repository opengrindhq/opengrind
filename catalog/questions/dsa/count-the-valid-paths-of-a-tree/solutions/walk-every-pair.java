class Solution {
    public long countPaths(int n, int[][] edges) {
        boolean[] prime = new boolean[n + 1];
        Arrays.fill(prime, true);
        prime[0] = false;
        prime[1] = false;
        for (int i = 2; i * i <= n; i++) {
            if (prime[i]) {
                for (int j = i * i; j <= n; j += i) prime[j] = false;
            }
        }
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        long total = 0;
        for (int a = 1; a <= n; a++) {
            // primes[b]: how many primes lie on the path from a to b, both ends included. -1: not reached yet.
            int[] primes = new int[n + 1];
            Arrays.fill(primes, -1);
            primes[a] = prime[a] ? 1 : 0;
            Deque<Integer> pending = new ArrayDeque<>();
            pending.push(a);
            while (!pending.isEmpty()) {
                int u = pending.pop();
                for (int w : adj.get(u)) {
                    if (primes[w] == -1) {
                        primes[w] = primes[u] + (prime[w] ? 1 : 0);
                        pending.push(w);
                    }
                }
            }
            // Count each pair once, from the smaller end.
            List<Integer> ends = new ArrayList<>();
            for (int b = a + 1; b <= n; b++) {
                if (primes[b] == 1) ends.add(b);
            }
            total += ends.size();
        }
        return total;
    }
}
