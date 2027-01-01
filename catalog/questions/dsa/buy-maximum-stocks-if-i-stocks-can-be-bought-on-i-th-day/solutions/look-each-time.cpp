#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxStocks(vector<int>& prices, int amount) {
        vector<int> unused(prices.size());
        iota(unused.begin(), unused.end(), 1);
        int left = amount, total = 0;
        while (!unused.empty()) {
            auto at = min_element(unused.begin(), unused.end(),
                                  [&](int a, int b) { return prices[a - 1] < prices[b - 1]; });
            int day = *at;
            int price = prices[day - 1];
            if (price > left) {
                break;
            }
            unused.erase(at);
            int affordable = left / price;
            int buy = min(day, affordable);
            int cost = buy * price;
            total += buy;
            left -= cost;
        }
        return total;
    }
};
