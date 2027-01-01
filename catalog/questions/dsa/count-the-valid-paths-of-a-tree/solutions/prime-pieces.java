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
        // Give each piece of non-prime nodes a number and keep its nodes.
        int[] pieceOf = new int[n + 1];
        Arrays.fill(pieceOf, -1);
        List<List<Integer>> pieces = new ArrayList<>();
        for (int s = 1; s <= n; s++) {
            if (prime[s] || pieceOf[s] != -1) continue;
            int piece = pieces.size();
            pieceOf[s] = piece;
            Deque<Integer> pending = new ArrayDeque<>();
            pending.push(s);
            List<Integer> members = new ArrayList<>();
            while (!pending.isEmpty()) {
                int u = pending.pop();
                members.add(u);
                for (int w : adj.get(u)) {
                    if (!prime[w] && pieceOf[w] == -1) {
                        pieceOf[w] = piece;
                        pending.push(w);
                    }
                }
            }
            pieces.add(members);
        }
        long total = 0;
        for (int p = 1; p <= n; p++) {
            if (!prime[p]) continue;
            long before = 0; // nodes in the pieces of p already counted
            for (int w : adj.get(p)) {
                long size = prime[w] ? 0 : pieces.get(pieceOf[w]).size();
                // Each node of this piece pairs with p itself and with every node counted before.
                long partners = 1 + before;
                long added = size * partners;
                total += added;
                before += size;
            }
        }
        return total;
    }
}
