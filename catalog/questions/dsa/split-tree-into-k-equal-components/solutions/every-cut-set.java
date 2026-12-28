class Solution {
    public boolean canSplitEqual(List<List<Integer>> adj, int k) {
        int n = adj.size();
        if (n % k != 0) return false;
        int need = n / k;
        // List the edges outward from node 0, so a is always joined to node 0 before b.
        List<int[]> walk = new ArrayList<>();
        walk.add(new int[] {-1, 0});
        for (int i = 0; i < walk.size(); i++) {
            int came = walk.get(i)[0], a = walk.get(i)[1];
            for (int b : adj.get(a)) {
                if (b != came) walk.add(new int[] {a, b});
            }
        }
        List<int[]> edges = walk.subList(1, walk.size());
        // k pieces take k - 1 cuts, so try every set of k - 1 edges.
        int m = k - 1, total = edges.size();
        int[] chosen = new int[m];
        for (int i = 0; i < m; i++) chosen[i] = i;
        while (true) {
            boolean[] cut = new boolean[total];
            for (int i : chosen) cut[i] = true;
            // A piece is named by its node nearest to node 0.
            int[] top = new int[n];
            int[] size = new int[n];
            for (int i = 0; i < total; i++) {
                int a = edges.get(i)[0], b = edges.get(i)[1];
                top[b] = cut[i] ? b : top[a];
            }
            for (int t : top) size[t]++;
            boolean good = true;
            for (int t : top) {
                if (size[t] != need) good = false;
            }
            if (good) return true;
            // Move on to the next set of m edges.
            int i = m - 1;
            while (i >= 0 && chosen[i] == total - m + i) i--;
            if (i < 0) return false;
            chosen[i]++;
            for (int j = i + 1; j < m; j++) chosen[j] = chosen[j - 1] + 1;
        }
    }
}
