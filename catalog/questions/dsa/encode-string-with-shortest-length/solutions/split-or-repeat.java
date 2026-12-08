class Solution {
    public String encodeString(String s) {
        int n = s.length();
        String[][] memo = new String[n + 1][n + 1];
        return best(s, 0, n, memo);
    }

    private String best(String s, int i, int j, String[][] memo) {
        if (memo[i][j] != null) return memo[i][j];
        String sub = s.substring(i, j);
        String result = sub;
        for (int k = i + 1; k < j; k++) {
            String cand = best(s, i, k, memo) + best(s, k, j, memo);
            if (cand.length() < result.length()) result = cand;
        }
        int length = j - i;
        int p = (sub + sub).indexOf(sub, 1);
        if (p < length) {
            String cand = (length / p) + "[" + best(s, i, i + p, memo) + "]";
            if (cand.length() < result.length()) result = cand;
        }
        memo[i][j] = result;
        return result;
    }
}
