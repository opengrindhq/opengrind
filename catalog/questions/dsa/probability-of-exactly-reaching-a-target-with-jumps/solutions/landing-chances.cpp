#include <vector>
using namespace std;

class Solution {
public:
    int bootsHelp(int n, int p, int x) {
        double pr = p / 100.0;
        double qr = (100 - p) / 100.0;
        double limit = x / 100.0;
        vector<double> dp(n + 1, 0.0); // dp[i]: the chance of ever landing on i
        dp[0] = 1.0;
        for (int i = 1; i <= n; i++) {
            double byTwo = 0.0;
            double byThree = 0.0;
            if (i >= 2) {
                double twoBack = dp[i - 2];
                byTwo = twoBack * pr; // the last jump was a 2
            }
            if (i >= 3) {
                double threeBack = dp[i - 3];
                byThree = threeBack * qr; // the last jump was a 3
            }
            double chance = byTwo + byThree;
            dp[i] = chance;
        }
        return dp[n] > limit ? 1 : 0;
    }
};
