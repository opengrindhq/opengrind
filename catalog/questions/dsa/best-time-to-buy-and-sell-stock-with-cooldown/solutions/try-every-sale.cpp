#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int n = prices.size();
        // best[k] is the most profit available from day k onward, when we own nothing.
        vector<int> best(n + 2, 0);
        for (int i = n - 1; i >= 0; i--) {
            int skip = best[i + 1];
            int trade = INT_MIN;  // best total if we buy on day i
            for (int j = i + 1; j < n; j++) {
                // Buy on day i, sell on day j, then day j + 1 is cooldown and buying is allowed from day j + 2.
                int total = prices[j] - prices[i] + best[j + 2];
                trade = max(trade, total);
            }
            best[i] = max(skip, trade);
        }
        return best[0];
    }
};
