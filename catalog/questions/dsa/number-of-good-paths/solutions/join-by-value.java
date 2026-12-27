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
            int a = e[0], b = e[1];
            int limit = Math.max(vals[a], vals[b]);
            int ra = find(parent, a);
            int rb = find(parent, b);
            Map<Integer, Integer> ma = counts.get(ra);
            Map<Integer, Integer> mb = counts.get(rb);
            // Every node holding the limit in one group pairs with every one in the other.
            long in_a = ma.getOrDefault(limit, 0);
            long in_b = mb.getOrDefault(limit, 0);
            long new_paths = in_a * in_b;
            answer += new_paths;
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
