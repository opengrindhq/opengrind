class Solution {
    public int minMaxPath(int n, int[][] edges, int source, int target) {
        int[][] ordered = edges.clone();
        Arrays.sort(ordered, (p, q) -> Integer.compare(p[2], q[2]));
        for (int k = 0; k < ordered.length; k++) {
            int limit = ordered[k][2];
            // Search again from the source, over the edges up to this one in weight order.
            List<List<Integer>> neighbours = new ArrayList<>();
            for (int i = 0; i < n; i++) neighbours.add(new ArrayList<>());
            for (int i = 0; i <= k; i++) {
                neighbours.get(ordered[i][0]).add(ordered[i][1]);
                neighbours.get(ordered[i][1]).add(ordered[i][0]);
            }
            boolean[] seen = new boolean[n];
            seen[source] = true;
            List<Integer> queue = new ArrayList<>();
            queue.add(source);
            for (int head = 0; head < queue.size(); head++) {
                for (int v : neighbours.get(queue.get(head))) {
                    if (!seen[v]) {
                        seen[v] = true;
                        queue.add(v);
                    }
                }
            }
            if (seen[target]) return limit;
        }
        return -1;
    }
}
