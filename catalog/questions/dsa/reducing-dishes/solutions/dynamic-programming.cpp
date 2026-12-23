#include <algorithm>
#include <climits>
#include <vector>

using namespace std;

class Solution {
public:
    int maxSatisfaction(vector<int>& satisfaction) {
        sort(satisfaction.begin(), satisfaction.end());
        int n = static_cast<int>(satisfaction.size());
        const int unreachable = INT_MIN;
        // dp[t]: the best score for exactly t of the dishes seen so far.
        vector<int> dp(n + 1, unreachable);
        dp[0] = 0;
        for (int score : satisfaction) {
            for (int t = n; t > 0; t--) {
                int before = dp[t - 1];
                int without = dp[t];
                if (before != unreachable) {
                    int gain = t * score;
                    int val = before + gain;
                    if (val > without) {
                        dp[t] = val;
                    }
                }
            }
        }
        int best = *max_element(dp.begin(), dp.end());
        return best > 0 ? best : 0;
    }
};
