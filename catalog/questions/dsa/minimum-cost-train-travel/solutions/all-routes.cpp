#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<vector<int>>& price) {
        return cheapestFrom(price, 0);
    }

private:
    int cheapestFrom(vector<vector<int>>& price, int i) {
        int n = price.size();
        if (i == n - 1) return 0;
        int cheapest = INT_MAX;
        for (int j = i + 1; j < n; j++) {
            cheapest = min(cheapest, price[i][j] + cheapestFrom(price, j));
        }
        return cheapest;
    }
};
