class Solution {
    public int countDiPermutations(String s) {
        final long MOD = 1_000_000_007L;
        int n = s.length();
        // ways[i][j]: arrangements that fit the first i letters and whose last number has rank j.
        long[][] ways = new long[n + 1][n + 1];
        ways[0][0] = 1;
        for (int i = 0; i < n; i++) {
            char letter = s.charAt(i);
            for (int j = 0; j <= i + 1; j++) {
                // The ranks the last number could have had before rank j was put after it.
                int low = letter == 'I' ? 0 : j;
                int high = letter == 'I' ? j - 1 : i;
                long total = 0;
                for (int k = low; k <= high; k++) total += ways[i][k];
                ways[i + 1][j] = total % MOD;
            }
        }
        long answer = 0;
        for (long w : ways[n]) answer = (answer + w) % MOD;
        return (int) answer;
    }
}
