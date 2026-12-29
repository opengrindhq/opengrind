#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCostCover(int n, vector<vector<int>>& orders) {
        const long long inf = 1LL << 60;
        vector<long long> best(n + 1, inf);  // best[k]: the cheapest way to serve the first k dishes
        best[0] = 0;
        vector<long long> totals(orders.size());
        for (int k = 1; k <= n; k++) {
            int dish = k - 1;
            // One total for each order: the cheapest cover before its first dish, plus its price.
            for (size_t i = 0; i < orders.size(); i++) {
                int left = orders[i][0], right = orders[i][1], cost = orders[i][2];
                totals[i] = left <= dish && dish <= right ? best[left] + cost : inf;
            }
            long long cheapest = *min_element(totals.begin(), totals.end());
            best[k] = cheapest;
        }
        return (int)best[n];
    }
};
