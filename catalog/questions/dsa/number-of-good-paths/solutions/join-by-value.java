class Solution {
    public int numberOfGoodPaths(int[] vals, int[][] edges) {
        int n = vals.length;
        int[] parent = new int[n];
        // For each group, how many of its nodes hold each value.
        List<Map<Integer, Integer>> counts = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            parent[i] = i;
            Map<Integer, Integer> m = new HashMap<>();
            m.put(vals[i], 1);
            counts.add(m);
        }

        // Join edges in order of the larger value at their ends, so each join is made at the value that limits it.
        int[][] order = edges.clone();
        Arrays.sort(order, (x, y) -> Math.max(vals[x[0]], vals[x[1]]) - Math.max(vals[y[0]], vals[y[1]]));
        long answer = n;
        for (int[] e : order) {
            int w = Math.max(vals[e[0]], vals[e[1]]);
            int ra = find(parent, e[0]);
            int rb = find(parent, e[1]);
            Map<Integer, Integer> ma = counts.get(ra);
            Map<Integer, Integer> mb = counts.get(rb);
            answer += (long) ma.getOrDefault(w, 0) * mb.getOrDefault(w, 0);
            if (ma.size() < mb.size()) {
                int t = ra;
                ra = rb;
                rb = t;
                Map<Integer, Integer> tm = ma;
                ma = mb;
                mb = tm;
            }
            parent[rb] = ra;
            for (Map.Entry<Integer, Integer> kv : mb.entrySet()) {
                ma.merge(kv.getKey(), kv.getValue(), Integer::sum);
            }
            mb.clear();
        }
        return (int) answer;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
