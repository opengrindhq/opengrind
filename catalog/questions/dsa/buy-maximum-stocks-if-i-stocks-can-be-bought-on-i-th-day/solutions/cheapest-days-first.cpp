#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxStocks(vector<int>& prices, int amount) {
        vector<pair<int, int>> days;
        for (int i = 0; i < (int)prices.size(); i++) {
            days.push_back({prices[i], i + 1});
        }
        sort(days.begin(), days.end());
        int left = amount, total = 0;
        for (auto& [price, day] : days) {
            int affordable = left / price;
            int buy = min(day, affordable);
            int cost = buy * price;
            total += buy;
            left -= cost;
        }
        return total;
    }
};
