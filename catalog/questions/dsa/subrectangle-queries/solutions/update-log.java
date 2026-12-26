class SubrectangleQueries {
    private final int[][] start;
    private final List<int[]> updates = new ArrayList<>();

    public SubrectangleQueries(int[][] rectangle) {
        start = new int[rectangle.length][];
        for (int r = 0; r < rectangle.length; r++) start[r] = rectangle[r].clone();
    }

    public void updateSubrectangle(int row1, int col1, int row2, int col2, int newValue) {
        updates.add(new int[] {row1, col1, row2, col2, newValue});
    }

    public int getValue(int row, int col) {
        for (int i = updates.size() - 1; i >= 0; i--) {
            int[] u = updates.get(i);
            int r1 = u[0], c1 = u[1], r2 = u[2], c2 = u[3], value = u[4];
            if (r1 <= row && row <= r2 && c1 <= col && col <= c2) return value;
        }
        return start[row][col];
    }
}
