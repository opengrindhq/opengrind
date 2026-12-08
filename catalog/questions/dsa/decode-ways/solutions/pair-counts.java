class Solution {
    public int numDecodings(String s) {
        int before = 1;
        int ways = s.charAt(0) != '0' ? 1 : 0;
        for (int i = 1; i < s.length(); i++) {
            int now = 0;
            if (s.charAt(i) != '0') now += ways;
            int two = (s.charAt(i - 1) - '0') * 10 + (s.charAt(i) - '0');
            if (two >= 10 && two <= 26) now += before;
            before = ways;
            ways = now;
        }
        return ways;
    }
}
