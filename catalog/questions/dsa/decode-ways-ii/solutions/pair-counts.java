class Solution {
    public int numDecodings(String s) {
        final long MOD = 1000000007L;
        long prev2 = 1;
        long prev1 = s.charAt(0) == '*' ? 9 : (s.charAt(0) == '0' ? 0 : 1);
        for (int i = 1; i < s.length(); i++) {
            char c = s.charAt(i);
            char p = s.charAt(i - 1);
            long single = c == '*' ? 9 : (c == '0' ? 0 : 1);
            long pair;
            if (p == '1') pair = c == '*' ? 9 : 1;
            else if (p == '2') pair = c == '*' ? 6 : (c <= '6' ? 1 : 0);
            else if (p == '*') pair = c == '*' ? 15 : (c <= '6' ? 2 : 1);
            else pair = 0;
            long cur = (single * prev1 + pair * prev2) % MOD;
            prev2 = prev1;
            prev1 = cur;
        }
        return (int) prev1;
    }
}
