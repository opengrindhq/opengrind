class Solution {
    public double getProbability(int[] balls) {
        int k = balls.length;
        int total = 0;
        for (int count : balls) total += count;
        int n = total / 2;

        long[][] binom = new long[total + 1][total + 1];
        for (int a = 0; a <= total; a++) {
            binom[a][0] = 1;
            for (int b = 1; b <= a; b++) binom[a][b] = binom[a - 1][b - 1] + binom[a - 1][b];
        }

        // ways[taken][d1][d2]: ways to put `taken` balls in box one so far, with d1 colors in box one and d2 in box two.
        long[][][] ways = new long[n + 1][k + 1][k + 1];
        ways[0][0][0] = 1;
        for (int color = 0; color < k; color++) {
            int count = balls[color];
            long[][][] nxt = new long[n + 1][k + 1][k + 1];
            for (int taken = 0; taken <= n; taken++) {
                for (int d1 = 0; d1 <= k; d1++) {
                    for (int d2 = 0; d2 <= k; d2++) {
                        long w = ways[taken][d1][d2];
                        if (w == 0) continue;
                        for (int c = 0; c <= count && taken + c <= n; c++) {
                            long picks = binom[count][c];
                            long added = w * picks;
                            int nd1 = d1 + (c > 0 ? 1 : 0);
                            int nd2 = d2 + (count - c > 0 ? 1 : 0);
                            nxt[taken + c][nd1][nd2] += added;
                        }
                    }
                }
            }
            ways = nxt;
        }

        long same = 0;
        for (int d = 0; d <= k; d++) same += ways[n][d][d];
        return (double) same / (double) binom[total][n];
    }
}
