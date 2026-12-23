#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(int k, vector<int>& prices) {
        best = 0;
        tryFrom(prices, 0, k, 0);
        return best;
    }

private:
    int best = 0;

    void tryFrom(const vector<int>& prices, int start, int tradesLeft, int total) {
        best = max(best, total);
        int n = prices.size();
        int daysLeft = n - start;
        if (tradesLeft == 0 || daysLeft < 2) return; // a trade needs two days
        for (int buyDay = start; buyDay < n; buyDay++) {
            for (int sellDay = buyDay + 1; sellDay < n; sellDay++) {
                int buy = prices[buyDay], sell = prices[sellDay];
                int gain = sell - buy;
                if (gain > 0) {
                    int after = total + gain;
                    tryFrom(prices, sellDay + 1, tradesLeft - 1, after);
                }
            }
        }
    }
};
