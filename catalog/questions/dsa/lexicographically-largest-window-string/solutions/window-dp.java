class Solution {
    public String largestWindowString(String s) {
        int n = s.length();
        // memo[l][r] is the largest string the window l..r can build; null means not worked out yet.
        String[][] memo = new String[n][n];
        String answer = best(s, 0, n - 1, memo);
        return answer;
    }

    private String best(String s, int l, int r, String[][] memo) {
        if (l > r) return "";
        if (memo[l][r] != null) return memo[l][r];
        char top = s.charAt(l);
        for (int i = l; i <= r; i++) top = (char) Math.max(top, s.charAt(i));
        String result = "";
        for (int i = l; i <= r; i++) {
            if (s.charAt(i) != top) continue;
            String right = best(s, i + 1, r, memo);
            String left = best(s, l, i - 1, memo);
            String rest = right.compareTo(left) >= 0 ? right : left;
            String candidate = top + rest;
            if (candidate.compareTo(result) > 0) result = candidate;
        }
        memo[l][r] = result;
        return result;
    }
}
