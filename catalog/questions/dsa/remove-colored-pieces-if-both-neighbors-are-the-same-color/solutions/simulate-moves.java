class Solution {
    public boolean winnerOfGame(String colors) {
        StringBuilder pieces = new StringBuilder(colors);
        int turn = 0; // 0 is Alice, 1 is Bob
        while (true) {
            char mine = turn == 0 ? 'A' : 'B';
            int found = -1;
            for (int i = 1; i + 1 < pieces.length(); i++) {
                if (pieces.charAt(i - 1) == mine && pieces.charAt(i) == mine && pieces.charAt(i + 1) == mine) {
                    found = i;
                    break;
                }
            }
            // The player to move has no legal removal and loses.
            if (found < 0) return turn == 1;
            pieces.deleteCharAt(found);
            turn ^= 1;
        }
    }
}
