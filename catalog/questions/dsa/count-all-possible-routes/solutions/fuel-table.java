class Solution {
    public int countRoutes(int[] locations, int start, int finish, int fuel) {
        final long MOD = 1_000_000_007L;
        int n = locations.length;
        // ways[f][c]: routes from city c to finish that burn at most f fuel.
        long[][] ways = new long[fuel + 1][n];
        for (int f = 0; f <= fuel; f++) {
            for (int c = 0; c < n; c++) {
                long total = (c == finish) ? 1 : 0; // the route that stops here
                for (int j = 0; j < n; j++) {
                    int d = Math.abs(locations[c] - locations[j]);
                    // d is at least 1, so row f - d is final
                    if (j != c && d <= f) total += ways[f - d][j];
                }
                ways[f][c] = total % MOD;
            }
        }
        return (int) ways[fuel][start];
    }
}
