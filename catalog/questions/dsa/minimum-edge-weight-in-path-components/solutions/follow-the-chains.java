class Solution {
    public int[][] pathComponents(int n, int[][] edges) {
        int[] nxt = new int[n];
        Arrays.fill(nxt, -1);
        int[] wt = new int[n];
        boolean[] hasIn = new boolean[n];
        for (int[] e : edges) {
            nxt[e[0]] = e[1];
            wt[e[0]] = e[2];
            hasIn[e[1]] = true;
        }
        List<int[]> result = new ArrayList<>();
        for (int start = 0; start < n; start++) {
            if (nxt[start] == -1 || hasIn[start]) continue;
            int node = start, low = wt[start];
            while (nxt[node] != -1) {
                int toll = wt[node];
                low = Math.min(low, toll);
                node = nxt[node];
            }
            result.add(new int[]{start, node, low});
        }
        return result.toArray(new int[0][]);
    }
}
