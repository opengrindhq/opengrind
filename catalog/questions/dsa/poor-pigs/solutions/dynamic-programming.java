import java.util.Arrays;

class Solution {
    public int poorPigs(int buckets, int minutesToDie, int minutesToTest) {
        int rounds = minutesToTest / minutesToDie;
        if (buckets <= 1) return 0;

        int maxP = 15; // one round is the worst case, and 2^15 is far past 1000 buckets
        // dp[p][r]: the most buckets p pigs can settle in r rounds.
        // double, because 101^15 doesn't fit in a long; counts near 1000 are exact.
        double[][] dp = new double[maxP + 1][rounds + 1];
        for (double[] row : dp) Arrays.fill(row, 1);

        for (int r = 1; r <= rounds; r++) {
            int rest = r - 1; // rounds left after this one
            for (int p = 1; p <= maxP; p++) {
                double sum = 0;
                double ways = 1; // ways to pick the k pigs that die
                for (int k = 0; k <= p; k++) {
                    sum += ways * dp[p - k][rest];
                    ways = ways * (p - k) / (k + 1);
                }
                dp[p][r] = sum;
            }
        }

        for (int p = 0; p <= maxP; p++) {
            if (dp[p][rounds] >= buckets) return p;
        }
        return maxP;
    }
}
