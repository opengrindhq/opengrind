import java.util.Arrays;

class Solution {
    public long minimumCost(String source, String target, char[] original, char[] changed, int[] cost) {
        final long INF = 1L << 60;
        // dist[i][j] is the cheapest way known to turn letter i into letter j. A letter stays itself for free.
        long[][] dist = new long[26][26];
        for (int i = 0; i < 26; i++) {
            Arrays.fill(dist[i], INF);
            dist[i][i] = 0;
        }
        for (int c = 0; c < original.length; c++) {
            int a = original[c] - 'a', b = changed[c] - 'a';
            dist[a][b] = Math.min(dist[a][b], cost[c]);
        }
        // Each letter k gets a turn as a stop: every pair i, j may now go i to k, then k to j.
        for (int k = 0; k < 26; k++)
            for (int i = 0; i < 26; i++)
                for (int j = 0; j < 26; j++) dist[i][j] = Math.min(dist[i][j], dist[i][k] + dist[k][j]);
        long total = 0;
        for (int p = 0; p < source.length(); p++) {
            int a = source.charAt(p) - 'a', b = target.charAt(p) - 'a';
            long price = dist[a][b];
            if (price >= INF) return -1;
            total += price;
        }
        return total;
    }
}
