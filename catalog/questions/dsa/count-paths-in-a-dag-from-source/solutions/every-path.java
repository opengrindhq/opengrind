class Solution {
    private List<List<Integer>> adj;
    private long total;

    public int countPaths(int n, int[][] edges, int source) {
        adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) adj.get(e[0]).add(e[1]);
        total = 0;
        walk(source);
        return (int) (total % 1000000007L);
    }

    private void walk(int v) {
        total++;
        for (int w : adj.get(v)) walk(w);
    }
}
