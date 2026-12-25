class Solution {
    public int stoneGameIi(int[] piles) {
        return play(piles, 0, 1);
    }

    // The most stones the player to move gets from pile i onward, with no memory of earlier turns.
    private int play(int[] piles, int i, int m) {
        int n = piles.length;
        if (i >= n) return 0;
        int rest = 0;
        for (int j = i; j < n; j++) rest += piles[j];
        int top = 0;
        for (int x = 1; x <= Math.min(2 * m, n - i); x++) {
            int theirs = play(piles, i + x, Math.max(m, x)); // what the other player then gets
            int mine = rest - theirs;
            top = Math.max(top, mine);
        }
        return top;
    }
}
