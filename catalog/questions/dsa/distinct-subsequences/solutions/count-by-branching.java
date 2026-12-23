class Solution {
    private String s, t;

    public int numDistinct(String s, String t) {
        this.s = s;
        this.t = t;
        return count(0, 0);
    }

    // From letter i of s on, with j letters of t already picked: how many ways finish t?
    private int count(int i, int j) {
        if (j == t.length()) return 1;
        if (s.length() - i < t.length() - j) return 0;
        String choice = "skip";
        int skip = count(i + 1, j);
        int use = 0;
        if (s.charAt(i) == t.charAt(j)) {
            choice = "use";
            use = count(i + 1, j + 1);
        }
        int ways = skip + use;
        return ways;
    }
}
