class Solution {
    public long minimumCost(String source, String target, char[] original, char[] changed, int[] cost) {
        final long INF = 1L << 60;
        // dist[a][b] is the cheapest way to turn letter a into letter b, through any chain of changes.
        long[][] dist = new long[26][26];
        for (int i = 0; i < 26; i++) {
            java.util.Arrays.fill(dist[i], INF);
            dist[i][i] = 0;
        }
        for (int i = 0; i < original.length; i++) {
            int a = original[i] - 'a', b = changed[i] - 'a';
            dist[a][b] = Math.min(dist[a][b], cost[i]);
        }
        for (int k = 0; k < 26; k++)
            for (int i = 0; i < 26; i++)
                for (int j = 0; j < 26; j++)
                    if (dist[i][k] + dist[k][j] < dist[i][j]) dist[i][j] = dist[i][k] + dist[k][j];
        long total = 0;
        for (int i = 0; i < source.length(); i++) {
            long d = dist[source.charAt(i) - 'a'][target.charAt(i) - 'a'];
            if (d >= INF) return -1;
            total += d;
        }
        return total;
    }
}
