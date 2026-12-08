#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices, int fee) {
        long long cash = 0;                  // best profit so far, holding no share
        long long holding = -prices[0];      // best profit so far, holding one share
        for (size_t i = 1; i < prices.size(); i++) {
            long long price = prices[i];
            // Both updates use the totals from the day before. The fee is paid when selling.
            long long newCash = max(cash, holding + price - fee);
            holding = max(holding, cash - price);
            cash = newCash;
        }
        return (int)cash;
    }
};
