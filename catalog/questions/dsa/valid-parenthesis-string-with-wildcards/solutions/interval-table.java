class Solution {
    // memo[i][j] says whether s[i..j-1] can be filled into a balanced sequence; null means not worked out yet.
    private Boolean[][] memo;

    public boolean canBalance(String s) {
        int n = s.length();
        memo = new Boolean[n + 1][n + 1];
        return solve(s, 0, n);
    }

    private boolean solve(String s, int i, int j) {
        if (i == j) return true;
        if ((j - i) % 2 == 1) return false;
        if (memo[i][j] != null) return memo[i][j];
        for (int k = i + 1; k < j; k += 2) {
            // Pair s[i] with s[k]. That leaves two parts: inner..k-1 inside the pair and rest..j-1 after it.
            char first = s.charAt(i), partner = s.charAt(k);
            int inner = i + 1, rest = k + 1;
            boolean fits = compatible(first, partner);
            boolean inside = fits && solve(s, inner, k);
            boolean after = inside && solve(s, rest, j);
            boolean works = fits && inside && after;
            memo[i][j] = works;
            if (works) break;
        }
        return memo[i][j];
    }

    private boolean compatible(char a, char b) {
        if (a == 'X' || b == 'X') {
            return (a == 'X' || a == '(' || a == '[' || a == '{') && (b == 'X' || b == ')' || b == ']' || b == '}');
        }
        return (a == '(' && b == ')') || (a == '[' && b == ']') || (a == '{' && b == '}');
    }
}
