#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices, int fee) {
        long long cash = 0;                  // best total so far, holding no share
        long long holding = -prices[0];      // best total so far, holding one share
        for (size_t i = 1; i < prices.size(); i++) {
            long long price = prices[i];
            // Work out both moves from the totals of the day before, then update.
            long long sell = holding + price - fee; // the fee is paid here, once for each trade
            long long buy = cash - price;
            cash = max(cash, sell);
            holding = max(holding, buy);
        }
        return (int)cash;
    }
};
