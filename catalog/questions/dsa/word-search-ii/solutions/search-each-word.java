class Solution {
    private static final int[] DR = {-1, 1, 0, 0};
    private static final int[] DC = {0, 0, -1, 1};

    public List<String> findWords(char[][] board, String[] words) {
        boolean[][] seen = new boolean[board.length][board[0].length];
        List<String> found = new ArrayList<>();
        for (String word : words) {
            if (onBoard(board, seen, word)) found.add(word);
        }
        return found;
    }

    private boolean onBoard(char[][] board, boolean[][] seen, String word) {
        for (int r = 0; r < board.length; r++) {
            for (int c = 0; c < board[0].length; c++) {
                if (walk(board, seen, r, c, word, 0)) return true;
            }
        }
        return false;
    }

    private boolean walk(char[][] board, boolean[][] seen, int r, int c, String word, int i) {
        if (board[r][c] != word.charAt(i)) return false;
        int matched = i + 1;  // letters of the word spelled so far
        if (matched == word.length()) return true;
        seen[r][c] = true;
        boolean spelled = false;
        for (int d = 0; d < 4 && !spelled; d++) {
            int nr = r + DR[d], nc = c + DC[d];
            if (nr >= 0 && nr < board.length && nc >= 0 && nc < board[0].length && !seen[nr][nc]) {
                spelled = walk(board, seen, nr, nc, word, matched);
            }
        }
        seen[r][c] = false;
        return spelled;
    }
}
