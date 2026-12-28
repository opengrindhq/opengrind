class Solution {
    public int[] countAtLeast(int n, int[][] ranges, int[] queries) {
        int m = ranges.length;
        int[] marks = new int[n + 1];
        for (int[] r : ranges) {
            int left = r[0], past = r[1] + 1;
            marks[left]++;
            marks[past]--;
        }
        int[] freq = new int[m + 2];
        int coins = 0;
        for (int i = 0; i < n; i++) {
            coins += marks[i];
            freq[coins]++;
        }
        int[] atLeast = new int[m + 2];
        for (int top = m; top >= 0; top--) {
            int more = atLeast[top + 1];
            atLeast[top] = freq[top] + more;
        }
        int[] out = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int x = queries[q];
            int count = x <= m ? atLeast[x] : 0;
            out[q] = count;
        }
        return out;
    }
}
