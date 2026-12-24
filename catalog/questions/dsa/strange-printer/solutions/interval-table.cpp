#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int strangePrinter(string s) {
        int n = (int)s.size();
        // dp[i][j] is the fewest turns that leave s[i..j] on the strip.
        vector<vector<int>> dp(n, vector<int>(n, 0));
        for (int i = n - 1; i >= 0; i--) {
            dp[i][i] = 1;
            for (int j = i + 1; j < n; j++) {
                int rest = dp[i][j - 1];
                int alone = rest + 1;  // print s[j] in its own turn
                int best = alone;
                for (int k = i; k < j; k++) {
                    if (s[k] == s[j]) {
                        // The turn that prints s[k] runs on to j. The letters between go on top of it.
                        int before = dp[i][k];
                        int between = (k + 1 <= j - 1) ? dp[k + 1][j - 1] : 0;
                        int shared = before + between;
                        best = min(best, shared);
                    }
                }
                dp[i][j] = best;
            }
        }
        return dp[0][n - 1];
    }
};
