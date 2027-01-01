class Solution {
    private static final long MOD = 1000000007L;

    public int countGreatArrays(int n, int m, int k) {
        int size = m + 1;
        // Pascal's triangle: choose[a][b] is the number of ways to pick b of a places.
        long[][] choose = new long[size][size];
        for (int a = 0; a < size; a++) {
            choose[a][0] = 1;
            for (int b = 1; b <= a; b++) choose[a][b] = choose[a - 1][b - 1] + choose[a - 1][b];
        }
        // partners[r][q]: how many values with q ones may sit next to one given value with r ones.
        long[][] partners = new long[size][size];
        for (int r = 0; r < size; r++) {
            long shared = choose[r][k]; // which k of its ones both values have
            int free = m - r; // the places where it has a 0
            for (int q = k; q < size; q++) partners[r][q] = shared * choose[free][q - k];
        }

        long[] values = choose[m]; // how many values have r ones
        long[] ways = new long[size]; // good arrays of this length that end at one given value with r ones
        Arrays.fill(ways, 1L);
        for (int length = 2; length <= n; length++) {
            long[] before = ways;
            ways = new long[size];
            for (int r = 0; r < size; r++) {
                long total = 0;
                for (int q = 0; q < size; q++) total = (total + partners[r][q] * before[q]) % MOD;
                ways[r] = total;
            }
        }

        long answer = 0;
        for (int r = 0; r < size; r++) answer = (answer + values[r] * ways[r]) % MOD;
        return (int) answer;
    }
}
