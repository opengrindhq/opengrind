class Solution {
    public int minRepaintCost(int[] colors, int[] costs, int[][] pairs) {
        int n = colors.length;
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        for (int[] p : pairs) {
            int ra = root(parent, p[0]), rb = root(parent, p[1]);
            if (ra != rb) parent[ra] = rb;
        }
        List<Map<Integer, Long>> paint = new ArrayList<>();
        for (int i = 0; i < n; i++) paint.add(new HashMap<>());
        for (int i = 0; i < n; i++) {
            paint.get(root(parent, i)).merge(colors[i], (long) costs[i], Long::sum);
        }
        long total = 0;
        for (Map<Integer, Long> m : paint) {
            long sum = 0, best = 0;
            for (long v : m.values()) {
                sum += v;
                best = Math.max(best, v);
            }
            total += sum - best;
        }
        return (int) total;
    }

    private int root(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
