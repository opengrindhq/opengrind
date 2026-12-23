#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(int k, vector<int>& prices) {
        const int NEG = INT_MIN / 2;
        // buy[j]: best total while holding one share, after at most j buys.
        // sell[j]: best total while holding nothing, after at most j finished trades.
        vector<int> buy(k + 1, NEG), sell(k + 1, 0);
        for (int day = 0; day < (int)prices.size(); day++) {
            int price = prices[day];
            vector<int> previousSell = sell;
            for (int j = 1; j <= k; j++) {
                int earned = previousSell[j - 1]; // what the trades before this one made
                int keep = buy[j];
                int bought = earned - price;
                buy[j] = max(keep, bought);
                int wait = sell[j];
                int sold = buy[j] + price;
                sell[j] = max(wait, sold);
            }
        }
        return sell[k];
    }
};
