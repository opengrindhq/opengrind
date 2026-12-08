class Solution {
    public String largestWindowString(String s) {
        String[][] memo = new String[s.length() + 1][s.length() + 1];
        return best(s, 0, s.length() - 1, memo);
    }

    private String best(String s, int l, int r, String[][] memo) {
        if (l > r) return "";
        if (memo[l][r + 1] != null) return memo[l][r + 1];
        char top = s.charAt(l);
        for (int i = l; i <= r; i++) top = (char) Math.max(top, s.charAt(i));
        String result = "";
        for (int i = l; i <= r; i++) {
            if (s.charAt(i) != top) continue;
            String right = best(s, i + 1, r, memo);
            String left = best(s, l, i - 1, memo);
            String candidate = s.charAt(i) + (right.compareTo(left) >= 0 ? right : left);
            if (candidate.compareTo(result) > 0) result = candidate;
        }
        memo[l][r + 1] = result;
        return result;
    }
}
