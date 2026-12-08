#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int countPalindromicSubsequences(string s) {
        const long long MOD = 1000000007LL;
        int n = s.size();
        vector<int> codes(n);
        for (int i = 0; i < n; i++) codes[i] = s[i] - 'a';
        // first[k][i]: first position at or after i holding letter k (n if none).
        // last[k][j]: last position at or before j holding letter k (-1 if none).
        vector<vector<int>> first(4, vector<int>(n + 1, n));
        vector<vector<int>> last(4, vector<int>(n, -1));
        for (int k = 0; k < 4; k++) {
            for (int i = n - 1; i >= 0; i--) first[k][i] = codes[i] == k ? i : first[k][i + 1];
            for (int j = 0; j < n; j++) last[k][j] = codes[j] == k ? j : (j > 0 ? last[k][j - 1] : -1);
        }
        vector<vector<long long>> dp(n + 1, vector<long long>(n + 1, 0));
        for (int i = n - 1; i >= 0; i--) {
            for (int j = i; j < n; j++) {
                long long total = 0;
                for (int k = 0; k < 4; k++) {
                    int lo = first[k][i];
                    if (lo > j) continue;
                    total += 1;
                    int hi = last[k][j];
                    if (lo < hi) total += 1 + dp[lo + 1][hi - 1];
                }
                dp[i][j] = total % MOD;
            }
        }
        return (int)dp[0][n - 1];
    }
};
