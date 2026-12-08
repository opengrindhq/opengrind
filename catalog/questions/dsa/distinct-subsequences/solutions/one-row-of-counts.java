class Solution {
    public int numDistinct(String s, String t) {
        int m = t.length();
        long[] ways = new long[m + 1];
        ways[0] = 1;
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            for (int j = m; j >= 1; j--) {
                if (c == t.charAt(j - 1)) ways[j] += ways[j - 1];
            }
        }
        return (int) ways[m];
    }
}
