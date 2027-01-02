class Solution {
    public int largestSquareHole(int n, int m, int[] hBars, int[] vBars) {
        int height = widestGap(hBars);
        int width = widestGap(vBars);
        int side = Math.min(height, width);
        return side * side;
    }

    private static int widestGap(int[] bars) {
        int best = 1; // with nothing taken out, a gap is one cell
        for (int first : bars) {
            int last = first;
            while (contains(bars, last + 1)) { // reads the whole list to find the next line
                last++;
            }
            int gap = last - first + 2; // from line first - 1 to line last + 1
            best = Math.max(best, gap);
        }
        return best;
    }

    private static boolean contains(int[] bars, int line) {
        for (int bar : bars) {
            if (bar == line) {
                return true;
            }
        }
        return false;
    }
}
