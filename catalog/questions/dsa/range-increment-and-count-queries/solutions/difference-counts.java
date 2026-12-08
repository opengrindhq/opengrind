class Solution {
    public int[] countAtLeast(int n, int[][] ranges, int[] queries) {
        int m = ranges.length;
        int[] marks = new int[n + 1];
        for (int[] r : ranges) {
            marks[r[0]]++;
            marks[r[1] + 1]--;
        }
        int[] freq = new int[m + 2];
        int coins = 0;
        for (int i = 0; i < n; i++) {
            coins += marks[i];
            freq[coins]++;
        }
        int[] atLeast = new int[m + 2];
        for (int x = m; x >= 0; x--) {
            atLeast[x] = atLeast[x + 1] + freq[x];
        }
        int[] out = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            out[i] = queries[i] <= m ? atLeast[queries[i]] : 0;
        }
        return out;
    }
}
