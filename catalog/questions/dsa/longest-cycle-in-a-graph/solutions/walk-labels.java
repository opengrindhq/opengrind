class Solution {
    public int longestCycle(int[] edges) {
        int n = edges.length;
        int[] walkOf = new int[n];
        int[] stepOf = new int[n];
        Arrays.fill(walkOf, -1);
        int best = -1;
        for (int start = 0; start < n; start++) {
            if (walkOf[start] != -1) continue;
            int node = start;
            int step = 0;
            while (node != -1 && walkOf[node] == -1) {
                walkOf[node] = start;
                stepOf[node] = step;
                step++;
                node = edges[node];
            }
            if (node != -1 && walkOf[node] == start) {
                int first = stepOf[node]; // when this walk first reached the node
                int loop = step - first;
                best = Math.max(best, loop);
            }
        }
        return best;
    }
}
