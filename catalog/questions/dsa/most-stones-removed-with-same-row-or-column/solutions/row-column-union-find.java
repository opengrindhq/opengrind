class Solution {
    public int removeStones(int[][] stones) {
        // Rows use indices 0 to 10000; columns are shifted up by COLUMN_OFFSET.
        final int COLUMN_OFFSET = 10001;
        int[] parent = new int[2 * COLUMN_OFFSET];
        for (int i = 0; i < parent.length; i++) {
            parent[i] = i;
        }
        boolean[] touched = new boolean[parent.length];
        for (int[] stone : stones) {
            int row = stone[0], col = COLUMN_OFFSET + stone[1];
            touched[row] = true;
            touched[col] = true;
            int rootRow = find(parent, row), rootCol = find(parent, col);
            if (rootRow != rootCol) {
                parent[rootRow] = rootCol;
            }
        }
        int groups = 0;
        for (int i = 0; i < parent.length; i++) {
            if (touched[i] && find(parent, i) == i) {
                groups++;
            }
        }
        return stones.length - groups;
    }

    private static int find(int[] parent, int line) {
        while (parent[line] != line) {
            parent[line] = parent[parent[line]]; // halve the path as we go
            line = parent[line];
        }
        return line;
    }
}
