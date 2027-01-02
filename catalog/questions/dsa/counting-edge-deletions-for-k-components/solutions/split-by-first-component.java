class Solution {
    public int countEdgeDeletions(int n, int k, int m) {
        long mod = m;
        long[][] binom = new long[n + 1][n + 1];
        for (int i = 0; i <= n; i++) {
            binom[i][0] = 1 % mod;
            for (int j = 1; j <= i; j++) {
                binom[i][j] = (binom[i - 1][j - 1] + binom[i - 1][j]) % mod;
            }
        }
        // graphs[size]: all graphs on size vertices, connected or not
        long[] graphs = new long[n + 1];
        for (int size = 0; size <= n; size++) {
            graphs[size] = powMod(2, (long) size * (size - 1) / 2, mod);
        }
        long[] conn = connectedCounts(n, mod, binom, graphs);
        // ways[size][pieces]: graphs on size vertices in exactly that many pieces
        long[][] ways = new long[n + 1][k + 1];
        ways[0][0] = 1 % mod;
        for (int size = 1; size <= n; size++) {
            for (int pieces = 1; pieces <= Math.min(k, size); pieces++) {
                // splits[piece]: graphs where vertex 1's piece has that many vertices
                long[] splits = new long[size + 1];
                for (int piece = 1; piece <= size; piece++) {
                    int others = size - piece;
                    long choose = binom[size - 1][piece - 1];
                    splits[piece] = choose * conn[piece] % mod * ways[others][pieces - 1] % mod;
                }
                long total = 0;
                for (long split : splits) {
                    total += split;
                }
                ways[size][pieces] = total % mod;
            }
        }
        long answer = ways[n][k];
        if (k == 1) {
            answer = (answer - 1 + mod) % mod;
        }
        return (int) answer;
    }

    private static long[] connectedCounts(int n, long mod, long[][] binom, long[] graphs) {
        // conn[size]: connected graphs on size vertices
        long[] conn = new long[n + 1];
        for (int size = 1; size <= n; size++) {
            long left = graphs[size];
            // take away the graphs where vertex 1's piece misses someone
            for (int piece = 1; piece < size; piece++) {
                int others = size - piece;
                long choose = binom[size - 1][piece - 1];
                long split = choose * conn[piece] % mod * graphs[others] % mod;
                left = (left - split + mod) % mod;
            }
            conn[size] = left;
        }
        return conn;
    }

    private static long powMod(long base, long exp, long mod) {
        long result = 1 % mod;
        base %= mod;
        while (exp > 0) {
            if ((exp & 1) == 1) {
                result = result * base % mod;
            }
            base = base * base % mod;
            exp >>= 1;
        }
        return result;
    }
}
