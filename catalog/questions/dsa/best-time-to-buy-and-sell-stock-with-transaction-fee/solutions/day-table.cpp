#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices, int fee) {
        int n = (int)prices.size();
        // cash[i]: the best total after day i with no share. holding[i]: the best total after day i with one share.
        vector<int> cash(n, 0), holding(n, 0);
        holding[0] = -prices[0];
        for (int i = 1; i < n; i++) {
            int price = prices[i];
            int wait = cash[i - 1];
            int keep = holding[i - 1];
            int sell = keep + price - fee; // the fee is paid here, once for each trade
            int buy = wait - price;
            cash[i] = max(wait, sell);
            holding[i] = max(keep, buy);
        }
        return cash[n - 1];
    }
};
