import java.util.Arrays;

class Solution {
    public int binomialMod(int n, int r, int p) {
        int[] row = {1};
        for (int items = 1; items <= n; items++) {
            int[] above = row;
            row = new int[items + 1];
            Arrays.fill(row, 1);
            for (int j = 1; j < items; j++) {
                // Leave the newest item and choose j, or take it and choose j - 1.
                row[j] = (above[j] + above[j - 1]) % p;
            }
        }
        return row[r];
    }
}
