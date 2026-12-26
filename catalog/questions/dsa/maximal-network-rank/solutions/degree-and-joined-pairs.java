import java.util.HashSet;
import java.util.Set;

class Solution {
    public int maximalNetworkRank(int n, int[][] roads) {
        int[] degree = new int[n];
        Set<Integer> joined = new HashSet<>();  // a pair is kept as one number: smaller city * n + larger city
        for (int[] road : roads) {
            int a = road[0], b = road[1];
            degree[a]++;
            degree[b]++;
            joined.add(Math.min(a, b) * n + Math.max(a, b));
        }
        int best = 0;
        for (int x = 0; x < n; x++) {
            for (int y = x + 1; y < n; y++) {
                int pair = x * n + y;
                int total = degree[x] + degree[y];
                int shared = joined.contains(pair) ? 1 : 0;
                int rank = total - shared;  // the shared road was counted at both ends
                best = Math.max(best, rank);
            }
        }
        return best;
    }
}
