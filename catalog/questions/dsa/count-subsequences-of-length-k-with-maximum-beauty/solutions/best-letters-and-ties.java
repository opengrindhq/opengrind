import java.util.Arrays;

class Solution {
    public int countKSubsequencesWithMaxBeauty(String s, int k) {
        final long MOD = 1_000_000_007L;
        long[] freq = new long[26];
        for (int i = 0; i < s.length(); i++) freq[s.charAt(i) - 'a']++;
        long[] counts = Arrays.stream(freq).filter(f -> f > 0).sorted().toArray();
        int distinct = counts.length;
        if (distinct < k) return 0;
        long cutoff = counts[distinct - k]; // sorted smallest first, so the k-th best is k from the end
        long ways = 1;
        int above = 0;
        int ties = 0;
        for (long count : freq) {
            if (count > cutoff) { // every best choice uses this letter
                ways = ways * count % MOD;
                above++;
            } else if (count == cutoff) { // this letter may fill one of the remaining places
                ties++;
            }
        }
        int need = k - above;
        // choose[i][j]: the ways to take j of the first i tied letters.
        long[][] choose = new long[ties + 1][need + 1];
        choose[0][0] = 1;
        for (int i = 1; i <= ties; i++) {
            choose[i][0] = 1;
            for (int j = 1; j <= Math.min(i, need); j++) {
                long leave = choose[i - 1][j];
                long take = choose[i - 1][j - 1];
                choose[i][j] = (leave + take) % MOD;
            }
        }
        long sets = choose[ties][need];
        long power = 1; // each tied letter taken can sit at any of its positions
        for (int t = 0; t < need; t++) power = power * cutoff % MOD;
        return (int) (ways * sets % MOD * power % MOD);
    }
}
