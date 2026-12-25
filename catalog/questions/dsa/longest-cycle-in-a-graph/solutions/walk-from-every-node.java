class Solution {
    public int longestCycle(int[] edges) {
        int n = edges.length;
        int best = -1;
        for (int start = 0; start < n; start++) {
            Map<Integer, Integer> stepOf = new HashMap<>(); // the step at which this walk reached each node
            int node = start;
            int step = 0;
            while (node != -1 && !stepOf.containsKey(node)) {
                stepOf.put(node, step);
                step++;
                node = edges[node];
            }
            if (node != -1) {
                int first = stepOf.get(node); // when this walk first reached the node
                int loop = step - first;
                best = Math.max(best, loop);
            }
        }
        return best;
    }
}
