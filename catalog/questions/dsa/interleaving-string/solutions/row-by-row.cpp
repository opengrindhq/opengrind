#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isInterleave(string s1, string s2, string s3) {
        int m = s1.size(), n = s2.size();
        if (m + n != (int)s3.size()) return false;
        // dp[j]: can the first i letters of s1 and the first j letters of s2 make the first i + j letters of s3?
        vector<bool> dp(n + 1, false);
        dp[0] = true;
        for (int j = 1; j <= n; j++) {
            char letter = s3[j - 1], s2Letter = s2[j - 1];
            dp[j] = dp[j - 1] && s2Letter == letter;
        }
        for (int i = 1; i <= m; i++) {
            char letter = s3[i - 1], s1Letter = s1[i - 1];
            dp[0] = dp[0] && s1Letter == letter;
            for (int j = 1; j <= n; j++) {
                letter = s3[i + j - 1];
                char s2Letter = s2[j - 1];
                bool above = dp[j], left = dp[j - 1];  // dp[j] still holds the row above, dp[j - 1] already this row
                bool fromS1 = above && s1Letter == letter;
                bool fromS2 = left && s2Letter == letter;
                dp[j] = fromS1 || fromS2;
            }
        }
        return dp[n];
    }
};
