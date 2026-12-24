import java.util.*;

class Solution {
    public boolean validTicTacToe(String[] board) {
        String target = board[0] + board[1] + board[2];
        int[][] lines = {{0, 1, 2}, {3, 4, 5}, {6, 7, 8}, {0, 3, 6}, {1, 4, 7}, {2, 5, 8}, {0, 4, 8}, {2, 4, 6}};
        Set<String> seen = new HashSet<>();
        Deque<String> todo = new ArrayDeque<>();
        todo.push(" ".repeat(9));
        while (!todo.isEmpty()) {
            String state = todo.pop();
            if (!seen.add(state)) continue;
            if (state.equals(target)) return true;
            boolean won = false;
            for (int[] line : lines) {
                char who = state.charAt(line[0]);
                if (who != ' ' && who == state.charAt(line[1]) && who == state.charAt(line[2])) won = true;
            }
            if (won) continue; // the game is over: no more marks
            int xCount = 0, oCount = 0;
            for (char c : state.toCharArray()) {
                if (c == 'X') xCount++;
                else if (c == 'O') oCount++;
            }
            char mark = xCount == oCount ? 'X' : 'O';
            for (int i = 0; i < 9; i++) {
                if (state.charAt(i) == ' ') {
                    todo.push(state.substring(0, i) + mark + state.substring(i + 1));
                }
            }
        }
        return false;
    }
}
