class Solution {
public:
    bool isSubsequence(string s, string t) {
        int n = (int)s.size(), m = (int)t.size();
        // lcs[i][j]: the most letters shared, in order, by the first i letters of s and the first j of t.
        vector<vector<int>> lcs(n + 1, vector<int>(m + 1, 0));
        for (int i = 1; i <= n; i++) {
            char a = s[i - 1];
            for (int j = 1; j <= m; j++) {
                char b = t[j - 1];
                int diag = lcs[i - 1][j - 1], up = lcs[i - 1][j], left = lcs[i][j - 1];
                int most;
                if (a == b) {
                    most = diag + 1;
                } else {
                    most = max(up, left);
                }
                lcs[i][j] = most;
            }
        }
        return lcs[n][m] == n;
    }
};
