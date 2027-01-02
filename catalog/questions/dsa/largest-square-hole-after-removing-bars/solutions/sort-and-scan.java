import java.util.Arrays;

class Solution {
    public int largestSquareHole(int n, int m, int[] hBars, int[] vBars) {
        int height = widestGap(hBars);
        int width = widestGap(vBars);
        int side = Math.min(height, width);
        return side * side;
    }

    private static int widestGap(int[] bars) {
        int[] values = bars.clone();
        Arrays.sort(values);
        int best = 1; // with nothing taken out, a gap is one cell
        int run = 0;
        for (int i = 0; i < values.length; i++) {
            int line = values[i];
            if (i > 0 && line == values[i - 1] + 1) {
                run++; // the next line on the board, so the same gap grows
            } else {
                run = 1; // a line between them stays, so a new gap starts
            }
            int gap = run + 1;
            best = Math.max(best, gap);
        }
        return best;
    }
}
