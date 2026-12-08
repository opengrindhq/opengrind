#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(int n, int a, int b) {
        vector<int> cost(n + 1, 0);
        cost[1] = a;
        for (int i = 2; i <= n; i++) {
            cost[i] = cost[i - 1] + a;
            if (i % 2 == 0) cost[i] = min(cost[i], cost[i / 2] + b);
        }
        return cost[n];
    }
};
