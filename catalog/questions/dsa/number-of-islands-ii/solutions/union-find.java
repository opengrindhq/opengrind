class Solution {
    public int[] countIslands(int n, int m, int[][] positions) {
        int[] parent = new int[n * m];
        Arrays.fill(parent, -1);
        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};
        int[] answers = new int[positions.length];
        int islands = 0;
        for (int k = 0; k < positions.length; k++) {
            int r = positions[k][0], c = positions[k][1];
            int cell = r * m + c;
            if (parent[cell] == -1) {
                parent[cell] = cell;
                int joins = 0;
                for (int d = 0; d < 4; d++) {
                    int nr = r + dr[d], nc = c + dc[d];
                    if (nr < 0 || nr >= n || nc < 0 || nc >= m) continue;
                    int other = nr * m + nc;
                    if (parent[other] == -1) continue;
                    int a = cell, b = other;
                    while (parent[a] != a) {
                        parent[a] = parent[parent[a]];
                        a = parent[a];
                    }
                    while (parent[b] != b) {
                        parent[b] = parent[parent[b]];
                        b = parent[b];
                    }
                    if (a != b) {
                        parent[a] = b;
                        joins++;
                    }
                }
                islands += 1 - joins;
            }
            answers[k] = islands;
        }
        return answers;
    }
}
