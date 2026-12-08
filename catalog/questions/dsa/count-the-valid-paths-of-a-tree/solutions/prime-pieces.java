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
        // Label each piece of non-prime nodes and record its size.
        int[] comp = new int[n + 1];
        Arrays.fill(comp, -1);
        List<Long> sizes = new ArrayList<>();
        for (int s = 1; s <= n; s++) {
            if (prime[s] || comp[s] != -1) continue;
            int id = sizes.size();
            comp[s] = id;
            Deque<Integer> pending = new ArrayDeque<>();
            pending.push(s);
            long size = 0;
            while (!pending.isEmpty()) {
                int u = pending.pop();
                size++;
                for (int w : adj.get(u)) {
                    if (!prime[w] && comp[w] == -1) {
                        comp[w] = id;
                        pending.push(w);
                    }
                }
            }
            sizes.add(size);
        }
        long total = 0;
        for (int p = 1; p <= n; p++) {
            if (!prime[p]) continue;
            long s = 0, squares = 0;
            for (int w : adj.get(p)) {
                if (prime[w]) continue;
                long size = sizes.get(comp[w]);
                s += size;
                squares += size * size;
            }
            total += s + (s * s - squares) / 2;
        }
        return total;
    }
}
