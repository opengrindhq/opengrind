class Solution {
    private static final int MOD = 1_000_000_007;

    public int countWinningSequences(String s) {
        return play(s, 0, -1, 0);
    }

    // How many ways to play rounds i, i + 1, ... end with Bob ahead.
    private static int play(String s, int i, int last, int lead) {
        if (i == s.length()) return lead > 0 ? 1 : 0;
        long wins = 0;
        for (int move = 0; move < 3; move++) {
            if (move != last) wins += play(s, i + 1, move, lead + gain(move, code(s.charAt(i))));
        }
        return (int) (wins % MOD);
    }

    // Each move beats the one before it, going round.
    private static int code(char c) {
        return c == 'F' ? 0 : (c == 'W' ? 1 : 2);
    }

    private static int gain(int bob, int alice) {
        int d = (bob - alice + 3) % 3;
        return d == 1 ? 1 : (d == 2 ? -1 : 0);
    }
}
