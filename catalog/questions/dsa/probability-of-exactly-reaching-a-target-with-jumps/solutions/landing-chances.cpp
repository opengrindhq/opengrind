#include <vector>
using namespace std;

class Solution {
public:
    int bootsHelp(int n, int p, int x) {
        double pr = p / 100.0;
        double qr = (100 - p) / 100.0;
        vector<double> dp(n + 1, 0.0);
        dp[0] = 1.0;
        for (int i = 1; i <= n; i++) {
            double total = 0.0;
            if (i >= 2) total += dp[i - 2] * pr;
            if (i >= 3) total += dp[i - 3] * qr;
            dp[i] = total;
        }
        return dp[n] > x / 100.0 ? 1 : 0;
    }
};
