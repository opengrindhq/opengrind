class Solution {
    public int mstWeight(int n, int[][] edges) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        Arrays.sort(edges, (a, b) -> a[2] - b[2]);
        long total = 0;
        for (int[] e : edges) {
            int ru = e[0], rv = e[1];
            while (parent[ru] != ru) {
                parent[ru] = parent[parent[ru]];
                ru = parent[ru];
            }
            while (parent[rv] != rv) {
                parent[rv] = parent[parent[rv]];
                rv = parent[rv];
            }
            if (ru != rv) {
                parent[ru] = rv;
                total += e[2];
            }
        }
        return (int) total;
    }
}
