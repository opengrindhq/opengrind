class Solution {
    public int maxSizeSlices(int[] slices) {
        int m = slices.length;
        if (m == 0) return 0;
        int best = 0;
        // Try every slice as this round's pick, then play every game on the slices left.
        for (int first = 0; first < m; first++) {
            int size = slices[first];
            // Alice takes slice (first - 1 + m) % m and Bob takes slice (first + 1) % m.
            // What is left, clockwise, starting just after Bob's slice.
            int[] left = new int[m - 3];
            for (int k = 2; k < m - 1; k++) left[k - 2] = slices[(first + k) % m];
            int rest = maxSizeSlices(left);
            int total = size + rest;
            best = Math.max(best, total);
        }
        return best;
    }
}
