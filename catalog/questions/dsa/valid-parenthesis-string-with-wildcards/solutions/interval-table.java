class Solution {
    public boolean canBalance(String s) {
        int n = s.length();
        Boolean[][] memo = new Boolean[n + 1][n + 1];
        return solve(s, 0, n, memo);
    }

    private boolean solve(String s, int i, int j, Boolean[][] memo) {
        if (i == j) return true;
        if ((j - i) % 2 == 1) return false;
        if (memo[i][j] != null) return memo[i][j];
        boolean result = false;
        for (int k = i + 1; k < j && !result; k += 2) {
            if (compatible(s.charAt(i), s.charAt(k)) && solve(s, i + 1, k, memo) && solve(s, k + 1, j, memo)) {
                result = true;
            }
        }
        memo[i][j] = result;
        return result;
    }

    private boolean compatible(char a, char b) {
        if (a == 'X' || b == 'X') {
            return (a == 'X' || a == '(' || a == '[' || a == '{') && (b == 'X' || b == ')' || b == ']' || b == '}');
        }
        return (a == '(' && b == ')') || (a == '[' && b == ']') || (a == '{' && b == '}');
    }
}
