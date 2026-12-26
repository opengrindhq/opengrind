class Solution {
    public int[] minimumCost(int n, int[][] edges, int[][] query) {
        // Every weight is below 2^17, so ANDing a weight into 17 set bits gives that weight.
        final int allBits = (1 << 17) - 1;
        int[] parent = new int[n];
        // cost[root] is the AND of every link weight inside that root's piece of stations.
        int[] cost = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
            cost[i] = allBits;
        }
        for (int[] e : edges) {
            int w = e[2];
            int ru = e[0];
            while (parent[ru] != ru) {
                parent[ru] = parent[parent[ru]];
                ru = parent[ru];
            }
            int rv = e[1];
            while (parent[rv] != rv) {
                parent[rv] = parent[parent[rv]];
                rv = parent[rv];
            }
            int merged;
            if (ru != rv) {
                parent[ru] = rv;
                merged = cost[ru] & cost[rv] & w;
            } else {
                merged = cost[rv] & w;
            }
            cost[rv] = merged;
        }
        int[] answers = new int[query.length];
        for (int q = 0; q < query.length; q++) {
            int rs = query[q][0];
            while (parent[rs] != rs) {
                parent[rs] = parent[parent[rs]];
                rs = parent[rs];
            }
            int rt = query[q][1];
            while (parent[rt] != rt) {
                parent[rt] = parent[parent[rt]];
                rt = parent[rt];
            }
            answers[q] = rs == rt ? cost[rs] : -1;
        }
        return answers;
    }
}
