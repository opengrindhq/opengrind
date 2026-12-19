class Solution {
    public int numDecodings(String s) {
        int before = 1;                              // ways to cut no digits at all: one, cut nothing
        int ways = s.charAt(0) != '0' ? 1 : 0;       // ways to cut the first digit
        for (int i = 1; i < s.length(); i++) {
            int now = 0;
            if (s.charAt(i) != '0') now += ways;     // the last piece is s[i] alone
            String pair = s.substring(i - 1, i + 1);
            if (Integer.parseInt(pair) >= 10 && Integer.parseInt(pair) <= 26) now += before;  // the last piece is the pair
            before = ways;
            ways = now;
        }
        return ways;
    }
}
