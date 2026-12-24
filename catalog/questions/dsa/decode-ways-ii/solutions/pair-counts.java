class Solution {
    // How many letters c can be on its own.
    private static long single(char c) {
        if (c == '*') return 9;
        return c == '0' ? 0 : 1;
    }

    // How many codes from 10 to 26 the two characters p and c can make.
    private static long pair(char p, char c) {
        if (p == '1') return c == '*' ? 9 : 1;
        if (p == '2') return c == '*' ? 6 : (c <= '6' ? 1 : 0);
        if (p == '*') return c == '*' ? 15 : (c <= '6' ? 2 : 1);
        return 0;
    }

    public int numDecodings(String s) {
        final long MOD = 1000000007L;
        // prev1: the ways for the characters so far. prev2: the ways without the last of them.
        long prev2 = 1;
        long prev1 = single(s.charAt(0));
        for (int i = 1; i < s.length(); i++) {
            char p = s.charAt(i - 1), c = s.charAt(i); // the last two characters
            long alone = single(c); // the last piece is c on its own
            long paired = pair(p, c); // the last piece is p and c together
            long cur = (alone * prev1 + paired * prev2) % MOD;
            prev2 = prev1;
            prev1 = cur;
        }
        return (int) prev1;
    }
}
