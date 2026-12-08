class Solution {
    public int[] countWithPrimeFactors(int[] lows, int[] highs, int[] counts) {
        final int limit = 10000;
        int[] distinct = new int[limit + 1];
        for (int p = 2; p <= limit; p++) {
            if (distinct[p] == 0) {
                for (int m = p; m <= limit; m += p) distinct[m]++;
            }
        }
        int[][] prefix = new int[11][limit + 1];
        for (int x = 1; x <= limit; x++) {
            for (int k = 0; k <= 10; k++) prefix[k][x] = prefix[k][x - 1];
            prefix[distinct[x]][x]++;
        }
        int[] answer = new int[lows.length];
        for (int i = 0; i < lows.length; i++) {
            int n = counts[i];
            answer[i] = prefix[n][highs[i]] - prefix[n][lows[i] - 1];
        }
        return answer;
    }
}
