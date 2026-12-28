class Solution {
    public boolean xorGame(int[] nums) {
        return moverWins(nums);
    }

    private boolean moverWins(int[] board) {
        int total = 0;
        for (int x : board) total ^= x;
        if (total == 0) return true;
        for (int i = 0; i < board.length; i++) {
            int[] rest = new int[board.length - 1];
            for (int j = 0; j < rest.length; j++) rest[j] = j < i ? board[j] : board[j + 1];
            boolean otherWins = moverWins(rest);
            if (!otherWins) return true;
        }
        return false;
    }
}
