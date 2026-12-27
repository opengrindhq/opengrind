import java.util.Arrays;

class Solution {
    public boolean placeWordInCrossword(char[][] board, String word) {
        return fitsAcross(board, word) || fitsDown(board, word);
    }

    private static boolean fitsAcross(char[][] board, String word) {
        for (int row = 0; row < board.length; row++) {
            if (fitsInLine(board[row], word)) return true;
        }
        return false;
    }

    private static boolean fitsDown(char[][] board, String word) {
        for (int col = 0; col < board[0].length; col++) {
            char[] column = new char[board.length];
            for (int row = 0; row < board.length; row++) column[row] = board[row][col];
            if (fitsInLine(column, word)) return true;
        }
        return false;
    }

    // A stretch ends at a blocked cell, or just past the last cell. The word must fill one exactly.
    private static boolean fitsInLine(char[] line, String word) {
        int start = 0;
        for (int end = 0; end <= line.length; end++) {
            if (end == line.length || line[end] == '#') {
                char[] stretch = Arrays.copyOfRange(line, start, end);
                int length = stretch.length;
                if (length == word.length()) {
                    boolean forwards = fills(stretch, word);
                    boolean backwards = fills(stretch, new StringBuilder(word).reverse().toString());
                    if (forwards || backwards) return true;
                }
                start = end + 1;
            }
        }
        return false;
    }

    private static boolean fills(char[] stretch, String letters) {
        for (int k = 0; k < stretch.length; k++) {
            char letter = letters.charAt(k);
            char cell = stretch[k];
            if (cell != ' ' && cell != letter) return false;
        }
        return true;
    }
}
