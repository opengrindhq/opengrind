#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<vector<int>>& price) {
        int n = price.size();
        vector<int> best(n, 0);
        for (int j = 1; j < n; j++) {
            best[j] = INT_MAX;
            for (int i = 0; i < j; i++) {
                best[j] = min(best[j], best[i] + price[i][j]);
            }
        }
        return best[n - 1];
    }
};
