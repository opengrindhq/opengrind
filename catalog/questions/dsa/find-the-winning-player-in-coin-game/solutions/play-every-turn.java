class Solution {
    public String winningPlayer(int x, int y) {
        String player = "Alice", other = "Bob";
        while (true) {
            boolean can_move = x >= 1 && y >= 4;  // a turn is always one coin worth 75 and four worth 10
            if (!can_move) return other;          // the player to move is stuck, so the other one wins
            x -= 1;
            y -= 4;
            String next = other;
            other = player;
            player = next;
        }
    }
}
