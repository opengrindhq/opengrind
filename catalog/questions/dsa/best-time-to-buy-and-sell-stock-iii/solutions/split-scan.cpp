#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    // The buy day and sell day of the best single trade among days first to last, both included.
    pair<int, int> bestTrade(const vector<int>& prices, int first, int last) {
        int buy = first, sell = first, lowest = first;
        for (int day = first; day <= last; day++) {
            if (prices[day] < prices[lowest]) lowest = day;
            if (prices[day] - prices[lowest] > prices[sell] - prices[buy]) {
                buy = lowest;
                sell = day;
            }
        }
        return {buy, sell};
    }

public:
    int maxProfit(vector<int>& prices) {
        int n = (int)prices.size();
        int bestTotal = 0;
        for (int split = 0; split < n; split++) {
            auto [leftBuy, leftSell] = bestTrade(prices, 0, split);
            auto [rightBuy, rightSell] = bestTrade(prices, split, n - 1);
            int left = prices[leftSell] - prices[leftBuy];
            int right = prices[rightSell] - prices[rightBuy];
            int total = left + right;
            bestTotal = max(bestTotal, total);
        }
        return bestTotal;
    }
};
