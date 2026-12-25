import java.util.Arrays;

class Solution {
    public long minimumCost(String source, String target, char[] original, char[] changed, int[] cost) {
        final long INF = 1L << 60;
        // table[i][j] is the cheapest way to turn letter i into letter j, one row for each starting letter.
        long[][] table = new long[26][];
        for (int start = 0; start < 26; start++) {
            long[] dist = new long[26];
            Arrays.fill(dist, INF);
            dist[start] = 0;
            // Go over every change until nothing gets cheaper. A cheapest chain has at most 25 changes.
            for (int round = 0; round < 26; round++) {
                boolean moved = false;
                for (int c = 0; c < original.length; c++) {
                    int a = original[c] - 'a', b = changed[c] - 'a';
                    if (dist[a] + cost[c] < dist[b]) {
                        dist[b] = dist[a] + cost[c];
                        moved = true;
                    }
                }
                if (!moved) break;
            }
            table[start] = dist;
        }
        long total = 0;
        for (int p = 0; p < source.length(); p++) {
            long price = table[source.charAt(p) - 'a'][target.charAt(p) - 'a'];
            if (price >= INF) return -1;
            total += price;
        }
        return total;
    }
}
