#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
    int best = INT_MAX;

    // Houses 0 to i - 1 are done: the last one has colour `previous`, and they make `count` neighborhoods for `total`.
    void walk(const vector<int>& houses, const vector<vector<int>>& cost, int n, int target,
              int i, int previous, int count, int total) {
        if (i == (int)houses.size()) {
            if (count == target) best = min(best, total);
            return;
        }
        for (int colour = 1; colour <= n; colour++) {
            if (houses[i] != 0 && houses[i] != colour) continue;  // already painted another colour
            int paid = houses[i] == 0 ? cost[i][colour - 1] : 0;
            walk(houses, cost, n, target, i + 1, colour, count + (colour != previous), total + paid);
        }
    }

public:
    int minCost(vector<int>& houses, vector<vector<int>>& cost, int m, int n, int target) {
        best = INT_MAX;
        walk(houses, cost, n, target, 0, 0, 0, 0);
        return best == INT_MAX ? -1 : best;
    }
};
