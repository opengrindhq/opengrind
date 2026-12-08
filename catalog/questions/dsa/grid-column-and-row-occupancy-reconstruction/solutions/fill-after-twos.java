class Solution {
    public int[][] reconstructOccupancy(int[] columnCounts, int top, int bottom) {
        int n = columnCounts.length;
        int[] topRow = new int[n];
        int[] bottomRow = new int[n];
        List<Integer> singles = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (columnCounts[i] == 2) {
                topRow[i] = 1;
                bottomRow[i] = 1;
                top--;
                bottom--;
            } else if (columnCounts[i] == 1) {
                singles.add(i);
            }
        }
        if (top < 0 || bottom < 0 || top + bottom != singles.size()) return new int[0][0];
        for (int k = 0; k < singles.size(); k++) {
            if (k < top) topRow[singles.get(k)] = 1;
            else bottomRow[singles.get(k)] = 1;
        }
        return new int[][] {topRow, bottomRow};
    }
}
