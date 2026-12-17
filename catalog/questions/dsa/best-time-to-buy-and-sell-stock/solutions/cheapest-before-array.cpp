#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& prices) {
        int n = (int)prices.size();
        // cheapest[i] is the lowest price on any of days 0..i.
        vector<int> cheapest(n, 0);
        cheapest[0] = prices[0];
        for (int i = 1; i < n; i++) {
            cheapest[i] = min(cheapest[i - 1], prices[i]);
        }
        int best = 0;
        for (int sell = 1; sell < n; sell++) {
            int cost = cheapest[sell - 1]; // the cheapest day before the sale
            int profit = prices[sell] - cost;
            best = max(best, profit);
        }
        return best;
    }
};
