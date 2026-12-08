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
        long long budget = amount;
        long long total = 0;
        for (auto& d : days) {
            long long price = d.first, limit = d.second;
            long long buy = min(limit, budget / price);
            total += buy;
            budget -= buy * price;
        }
        return (int)total;
    }
};
