class Solution {
    public int[] findPattern(int[][] matrix, String[] pattern) {
        int rows = matrix.length, cols = matrix[0].length;
        int pr = pattern.length, pc = pattern[0].length();
        for (int top = 0; top + pr <= rows; top++) {
            for (int left = 0; left + pc <= cols; left++) {
                boolean ok = true;
                // Number the block's cells from 0, row by row.
                for (int cell = 0; cell < pr * pc && ok; cell++) {
                    int i = cell / pc, j = cell % pc;
                    char ch = pattern[i].charAt(j);
                    int d = matrix[top + i][left + j];
                    if (Character.isDigit(ch)) {
                        ok = (ch - '0' == d);
                        continue;
                    }
                    for (int earlier = 0; earlier < cell && ok; earlier++) {
                        int i2 = earlier / pc, j2 = earlier % pc;
                        char ch2 = pattern[i2].charAt(j2);
                        int d2 = matrix[top + i2][left + j2];
                        // Same letter must mean same digit, and the other way round.
                        if (!Character.isDigit(ch2) && (ch == ch2) != (d == d2)) ok = false;
                    }
                }
                if (ok) return new int[]{top, left};
            }
        }
        return new int[]{-1, -1};
    }
}
