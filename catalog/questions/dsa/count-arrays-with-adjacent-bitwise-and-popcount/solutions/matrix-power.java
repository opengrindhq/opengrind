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
        // paths[r][q]: ways to go from one given value with r ones to any value with q ones, `jump` places away.
        // For a jump of 1 these are its partners: share k ones, and put the other q - k where it has a 0.
        long[][] paths = new long[size][size];
        for (int r = 0; r < size; r++)
            for (int q = k; q < size; q++)
                paths[r][q] = choose[r][k] * choose[m - r][q - k] % MOD;
        long[] values = choose[m]; // how many values have r ones

        long[] ways = new long[size]; // good arrays of this length that end at one given value with r ones
        Arrays.fill(ways, 1L);
        int length = 1;
        int jump = 1;
        while (length < n) {
            int left = n - length;
            if ((left & jump) != 0) { // this jump is one of the powers of two that add up to n - 1
                ways = matVec(paths, ways, size);
                length += jump;
            }
            paths = matMul(paths, paths, size);
            jump *= 2;
        }

        long answer = 0;
        for (int r = 0; r < size; r++) answer = (answer + values[r] * ways[r]) % MOD;
        return (int) answer;
    }

    private static long[][] matMul(long[][] a, long[][] b, int size) {
        long[][] res = new long[size][size];
        for (int i = 0; i < size; i++)
            for (int mid = 0; mid < size; mid++)
                for (int j = 0; j < size; j++)
                    res[i][j] = (res[i][j] + a[i][mid] * b[mid][j]) % MOD;
        return res;
    }

    private static long[] matVec(long[][] a, long[] v, int size) {
        long[] out = new long[size];
        for (int i = 0; i < size; i++)
            for (int j = 0; j < size; j++)
                out[i] = (out[i] + a[i][j] * v[j]) % MOD;
        return out;
    }
}
