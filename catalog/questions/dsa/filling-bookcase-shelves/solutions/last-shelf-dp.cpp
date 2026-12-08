#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int minHeightShelves(vector<vector<int>>& books, int shelfWidth) {
        int n = books.size();
        vector<int> dp(n + 1, 1e9);
        dp[0] = 0;

        for (int i = 1; i <= n; ++i) {
            int width = 0;
            int max_h = 0;
            for (int j = i - 1; j >= 0; --j) {
                width += books[j][0];
                if (width > shelfWidth) break;
                max_h = max(max_h, books[j][1]);
                dp[i] = min(dp[i], dp[j] + max_h);
            }
        }

        return dp[n];
    }
};
