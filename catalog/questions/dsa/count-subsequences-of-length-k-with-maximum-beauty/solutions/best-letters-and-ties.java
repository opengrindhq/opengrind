import java.util.Arrays;

class Solution {
    public int countKSubsequencesWithMaxBeauty(String s, int k) {
        final long MOD = 1_000_000_007L;
        long[] freq = new long[26];
        for (int i = 0; i < s.length(); i++) freq[s.charAt(i) - 'a']++;
        long[] counts = Arrays.stream(freq).filter(f -> f > 0).sorted().toArray();
        int distinct = counts.length;
        if (distinct < k) return 0;
        long cutoff = counts[distinct - k];
        long ways = 1;
        int above = 0;
        int ties = 0;
        for (long c : counts) {
            if (c > cutoff) {
                ways = ways * c % MOD;
                above++;
            } else if (c == cutoff) {
                ties++;
            }
        }
        int need = k - above;
        // Choose which tied letters fill the remaining places: C(ties, need), done with Pascal's rule.
        long[][] choose = new long[ties + 1][need + 1];
        for (int i = 0; i <= ties; i++) {
            choose[i][0] = 1;
            for (int j = 1; j <= Math.min(i, need); j++) {
                long fromDiagonal = choose[i - 1][j - 1];
                long fromAbove = (j <= i - 1) ? choose[i - 1][j] : 0;
                choose[i][j] = (fromDiagonal + fromAbove) % MOD;
            }
        }
        long power = 1;
        for (int t = 0; t < need; t++) power = power * cutoff % MOD;
        return (int) (ways * choose[ties][need] % MOD * power % MOD);
    }
}
