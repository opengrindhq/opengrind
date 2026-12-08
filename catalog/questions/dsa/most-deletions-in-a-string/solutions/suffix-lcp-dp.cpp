#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDeleteOperations(string s) {
        int n = (int)s.size();
        vector<int> dp(n + 1, 0), prev(n + 1, 0), cur(n + 1, 0);
        for (int i = n - 1; i >= 0; i--) {
            fill(cur.begin(), cur.end(), 0);
            for (int j = i + 1; j < n; j++) {
                if (s[j] == s[i]) cur[j] = prev[j + 1] + 1;
            }
            int best = 0;
            for (int len = 1; len <= (n - i) / 2; len++) {
                if (cur[i + len] >= len) best = max(best, dp[i + len]);
            }
            dp[i] = best + 1;
            swap(prev, cur);
        }
        return dp[0];
    }
};
