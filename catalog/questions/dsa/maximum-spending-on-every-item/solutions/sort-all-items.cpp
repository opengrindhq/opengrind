#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSpending(vector<vector<int>>& values) {
        vector<long long> prices;
        for (auto& row : values)
            for (int v : row) prices.push_back(v);
        sort(prices.begin(), prices.end());
        long long total = 0;
        for (size_t i = 0; i < prices.size(); i++)
            total += prices[i] * (long long)(i + 1);
        return total;
    }
};
