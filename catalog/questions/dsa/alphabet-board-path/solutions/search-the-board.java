import java.util.*;

class Solution {
    private static final String[] BOARD = {"abcde", "fghij", "klmno", "pqrst", "uvwxy", "z"};
    private static final char[] KEYS = {'U', 'D', 'L', 'R'};
    private static final int[][] MOVES = {{-1, 0}, {1, 0}, {0, -1}, {0, 1}};

    public String alphabetBoardPath(String target) {
        StringBuilder out = new StringBuilder();
        int r = 0, c = 0;
        for (char ch : target.toCharArray()) {
            // found: each letter reached so far, with the keys that reach it from the last letter typed.
            Map<Character, String> found = new HashMap<>();
            found.put(BOARD[r].charAt(c), "");
            Queue<int[]> queue = new ArrayDeque<>();
            queue.add(new int[] {r, c});
            while (!queue.isEmpty()) {
                int[] square = queue.poll();
                r = square[0];
                c = square[1];
                char letter = BOARD[r].charAt(c);
                if (letter == ch) break;
                for (int k = 0; k < 4; k++) {
                    int nr = r + MOVES[k][0], nc = c + MOVES[k][1];
                    if (nr >= 0 && nr < BOARD.length && nc >= 0 && nc < BOARD[nr].length()) {
                        char beside = BOARD[nr].charAt(nc);
                        if (!found.containsKey(beside)) {
                            found.put(beside, found.get(letter) + KEYS[k]);
                            queue.add(new int[] {nr, nc});
                        }
                    }
                }
            }
            out.append(found.get(ch)).append('!');
        }
        return out.toString();
    }
}
