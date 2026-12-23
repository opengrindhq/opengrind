#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindromeSubseq(string s) {
        int n = s.size();
        // dp[i][j]: the longest palindrome in the piece from s[i] to s[j]. An empty piece, j before i, stays 0.
        vector<vector<int>> dp(n, vector<int>(n, 0));
        for (int i = n - 1; i >= 0; i--) {
            char first = s[i];
            dp[i][i] = 1;
            for (int j = i + 1; j < n; j++) {
                char last = s[j];
                int inside = dp[i + 1][j - 1], below = dp[i + 1][j], left = dp[i][j - 1];
                if (first == last) {
                    // Keep both ends around the best of the piece inside them.
                    dp[i][j] = inside + 2;
                } else {
                    // Both ends can't stay: drop the first (below) or the last (left).
                    dp[i][j] = max(below, left);
                }
            }
        }
        return dp[0][n - 1];
    }
};
