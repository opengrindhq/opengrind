class Solution {
    public int[] timeTaken(int[][] edges) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Stepping into a node costs one step if its number is odd and two if it is even.
        int[] cost = new int[n];
        for (int v = 0; v < n; v++) cost[v] = (v % 2 == 1) ? 1 : 2;
        int[] times = new int[n];
        for (int start = 0; start < n; start++) {
            int[] marked = new int[n];
            Arrays.fill(marked, -1);
            marked[start] = 0;
            Deque<Integer> queue = new ArrayDeque<>();
            queue.add(start);
            int last = 0;
            while (!queue.isEmpty()) {
                int v = queue.poll();
                last = Math.max(last, marked[v]);
                for (int w : adj.get(v)) {
                    if (marked[w] < 0) {
                        marked[w] = marked[v] + cost[w];
                        queue.add(w);
                    }
                }
            }
            times[start] = last;
        }
        return times;
    }
}
