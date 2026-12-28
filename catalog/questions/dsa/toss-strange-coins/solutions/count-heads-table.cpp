#include <vector>
using namespace std;

class Solution {
public:
    double headsProbability(vector<double>& prob, int target) {
        int n = prob.size();
        // dp[j] is the chance of exactly j heads among the coins added so far.
        vector<double> dp(n + 1, 0.0);
        dp[0] = 1.0;
        for (double p : prob) {
            double q = 1 - p;
            // High to low, so dp[j - 1] still holds the chance from before this coin.
            for (int j = n; j >= 1; j--) {
                double tails = dp[j] * q;      // already j heads, and this coin lands tails
                double heads = dp[j - 1] * p;  // one head short, and this coin lands heads
                dp[j] = tails + heads;
            }
            dp[0] *= q;
        }
        return dp[target];
    }
};
