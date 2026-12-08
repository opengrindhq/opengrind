#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int holding = -prices[0];
        int sold = INT_MIN;
        int rest = 0;
        for (size_t i = 1; i < prices.size(); i++) {
            int previousSold = sold;
            sold = holding + prices[i];
            holding = max(holding, rest - prices[i]);
            rest = max(rest, previousSold);
        }
        return max(sold, rest);
    }
};
