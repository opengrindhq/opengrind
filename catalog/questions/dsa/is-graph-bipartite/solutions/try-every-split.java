import java.math.BigInteger;

class Solution {
    public boolean isBipartite(int[][] graph) {
        int n = graph.length;
        // 100 nodes make more splits than a long can count.
        BigInteger splits = BigInteger.ONE.shiftLeft(n);
        // Bit i of the mask says which group node i is in; try every assignment of the groups.
        for (BigInteger mask = BigInteger.ZERO; mask.compareTo(splits) < 0; mask = mask.add(BigInteger.ONE)) {
            int[] group = new int[n];
            for (int i = 0; i < n; i++) {
                group[i] = mask.testBit(i) ? 1 : 0;
            }
            // The first link found with both ends in one group, if there is one.
            int[] clash = null;
            for (int u = 0; u < n && clash == null; u++) {
                for (int v : graph[u]) {
                    if (group[u] == group[v]) {
                        clash = new int[] {u, v};
                        break;
                    }
                }
            }
            if (clash == null) {
                return true;
            }
        }
        return false;
    }
}
