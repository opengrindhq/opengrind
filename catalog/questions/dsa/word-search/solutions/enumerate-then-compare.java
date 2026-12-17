import java.util.ArrayList;
import java.util.List;

class Solution {
    public boolean exist(char[][] board, String word) {
        for (int r = 0; r < board.length; r++) {
            for (int c = 0; c < board[0].length; c++) {
                List<List<Integer>> path = new ArrayList<>();
                path.add(List.of(r, c));
                if (extend(board, word, path)) return true;
            }
        }
        return false;
    }

    // Build every path of the word's length that starts with these cells, and compare each whole one.
    private boolean extend(char[][] board, String word, List<List<Integer>> path) {
        if (path.size() == word.length()) {
            StringBuilder letters = new StringBuilder();
            for (List<Integer> cell : path) letters.append(board[cell.get(0)][cell.get(1)]);
            return letters.toString().equals(word);
        }
        List<Integer> last = path.get(path.size() - 1);
        int r = last.get(0), c = last.get(1);
        int[][] sides = {{r + 1, c}, {r - 1, c}, {r, c + 1}, {r, c - 1}};
        for (int[] side : sides) {
            int nr = side[0], nc = side[1];
            if (nr < 0 || nc < 0 || nr >= board.length || nc >= board[0].length) continue;
            if (path.contains(List.of(nr, nc))) continue;
            path.add(List.of(nr, nc));
            boolean found = extend(board, word, path);
            path.remove(path.size() - 1);
            if (found) return true;
        }
        return false;
    }
}
