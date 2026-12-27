import java.util.ArrayList;
import java.util.List;

class Solution {
    private int n;
    private long[] adj; // bit u of adj[v] is 1 when an edge joins u and v

    public int minimumVertexCover(int n, int[][] edges) {
        this.n = n;
        adj = new long[n + 1];
        for (int[] e : edges) {
            adj[e[0]] |= 1L << e[1];
            adj[e[1]] |= 1L << e[0];
        }
        return solve((1L << (n + 1)) - 2);
    }

    private List<Integer> nodesIn(long mask) {
        List<Integer> nodes = new ArrayList<>();
        for (int v = 1; v <= n; v++) if (((mask >> v) & 1) == 1) nodes.add(v);
        return nodes;
    }

    // The fewest nodes that cover every edge with both ends in mask.
    private int solve(long mask) {
        List<Integer> left = nodesIn(mask);
        int busiest = 0, most = 0;
        for (int v : left) {
            long ends = adj[v] & mask;
            int count = Long.bitCount(ends);
            if (count == 1) {
                // A node with one edge left: its neighbour is always in some smallest cover.
                List<Integer> take = nodesIn(ends);
                return take.size() + solve(mask & ~ends);
            }
            if (count > most) { busiest = v; most = count; }
        }
        if (most == 0) return 0;
        long rest = mask & ~(1L << busiest);
        List<Integer> take = List.of(busiest);
        int ifIn = take.size() + solve(rest);
        long ends = adj[busiest] & mask;
        take = nodesIn(ends);
        int ifOut = take.size() + solve(rest & ~ends);
        int fewest = Math.min(ifIn, ifOut);
        return fewest;
    }
}
