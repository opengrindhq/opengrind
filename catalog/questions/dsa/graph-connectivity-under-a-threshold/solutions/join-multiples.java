class Solution {
    public boolean[] areConnected(int n, int threshold, int[][] queries) {
        // parent[x] == x marks a root, the city that stands for its group.
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) parent[i] = i;

        // Join each usable divisor z to its multiples: 2z, 3z, and so on up to n.
        for (int z = threshold + 1; z <= n; z++) {
            for (int m = 2 * z; m <= n; m += z) {
                int rootM = find(parent, m), rootZ = find(parent, z);
                parent[rootM] = rootZ;
            }
        }

        boolean[] answer = new boolean[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int rootA = find(parent, queries[i][0]), rootB = find(parent, queries[i][1]);
            answer[i] = rootA == rootB;
        }
        return answer;
    }

    private static int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
