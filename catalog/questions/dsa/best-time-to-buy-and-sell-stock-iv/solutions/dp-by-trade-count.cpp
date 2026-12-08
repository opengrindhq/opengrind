#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(int k, vector<int>& prices) {
        const int NEG = INT_MIN / 2;
        // sell[j]: best profit after at most j completed trades, holding nothing.
        // buy[j]: best cash after at most j buys, holding one share.
        vector<int> buy(k + 1, NEG), sell(k + 1, 0);
        for (int price : prices) {
            vector<int> previousSell = sell;
            for (int j = 1; j <= k; j++) {
                buy[j] = max(buy[j], previousSell[j - 1] - price);
                sell[j] = max(sell[j], buy[j] + price);
            }
        }
        return sell[k];
    }
};
