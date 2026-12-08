#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minPaintCost(vector<vector<int>>& costs) {
        int low = 0, second = 0, lowColor = -1;
        for (const vector<int>& row : costs) {
            vector<int> dp(row.size());
            for (int c = 0; c < (int)row.size(); c++)
                dp[c] = row[c] + (c == lowColor ? second : low);
            lowColor = 0;
            for (int c = 1; c < (int)dp.size(); c++)
                if (dp[c] < dp[lowColor]) lowColor = c;
            low = dp[lowColor];
            second = INT_MAX;
            for (int c = 0; c < (int)dp.size(); c++)
                if (c != lowColor) second = min(second, dp[c]);
        }
        return low;
    }
};
