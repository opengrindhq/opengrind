import java.util.Arrays;

class Solution {
    public int largestSquareHole(int n, int m, int[] hBars, int[] vBars) {
        int side = Math.min(longestRun(hBars), longestRun(vBars)) + 1;
        return side * side;
    }

    private static int longestRun(int[] bars) {
        int[] values = bars.clone();
        Arrays.sort(values);
        int best = 1, run = 1;
        for (int i = 1; i < values.length; i++) {
            run = values[i] == values[i - 1] + 1 ? run + 1 : 1;
            best = Math.max(best, run);
        }
        return best;
    }
}
