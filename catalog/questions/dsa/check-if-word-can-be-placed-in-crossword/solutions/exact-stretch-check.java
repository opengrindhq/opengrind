class Solution {
    public boolean placeWordInCrossword(char[][] board, String word) {
        int m = board.length, n = board[0].length;
        for (int i = 0; i < m; i++) {
            if (fitsInLine(board[i], word)) return true;
        }
        for (int j = 0; j < n; j++) {
            char[] column = new char[m];
            for (int i = 0; i < m; i++) column[i] = board[i][j];
            if (fitsInLine(column, word)) return true;
        }
        return false;
    }

    // Splits the line at blocked cells; the word must fill one whole stretch, read either way.
    private static boolean fitsInLine(char[] line, String word) {
        int start = 0;
        for (int end = 0; end <= line.length; end++) {
            if (end == line.length || line[end] == '#') {
                if (end - start == word.length()
                        && (fills(line, start, word, false) || fills(line, start, word, true))) {
                    return true;
                }
                start = end + 1;
            }
        }
        return false;
    }

    private static boolean fills(char[] line, int start, String word, boolean backwards) {
        int len = word.length();
        for (int k = 0; k < len; k++) {
            char letter = backwards ? word.charAt(len - 1 - k) : word.charAt(k);
            char cell = line[start + k];
            if (cell != ' ' && cell != letter) return false;
        }
        return true;
    }
}
