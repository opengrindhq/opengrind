class Solution {
    public int removeBoxes(int[] boxes) {
        return bestFrom(boxes);
    }

    // The highest score for a row that still stands.
    private int bestFrom(int[] row) {
        int best = 0;
        for (int i = 0; i < row.length; i++) {
            for (int j = i; j < row.length; j++) {
                if (row[j] != row[i]) break;
                int size = j - i + 1;
                int score = size * size;
                int[] left = new int[row.length - size];
                System.arraycopy(row, 0, left, 0, i);
                System.arraycopy(row, j + 1, left, i, row.length - j - 1);
                int rest = bestFrom(left);
                best = Math.max(best, score + rest);
            }
        }
        return best;
    }
}
