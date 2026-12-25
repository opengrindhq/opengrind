#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSearchCost(vector<int>& keys, vector<int>& freq) {
        int n = keys.size();
        vector<int> prefix(n + 1, 0);
        for (int k = 0; k < n; k++) prefix[k + 1] = prefix[k] + freq[k];
        // cost[i][j] is the cheapest tree for the keys at i .. j-1. A run with no keys costs 0.
        vector<vector<int>> cost(n + 1, vector<int>(n + 1, 0));
        for (int length = 1; length <= n; length++) {
            for (int i = 0; i + length <= n; i++) {
                int j = i + length;
                int weight = prefix[j] - prefix[i];
                int cheapest = INT_MAX;
                for (int r = i; r < j; r++) {
                    // The key at r goes on top. Both sides are shorter runs, already solved.
                    int left = cost[i][r];
                    int right = cost[r + 1][j];
                    int total = weight + left + right;
                    cheapest = min(cheapest, total);
                }
                cost[i][j] = cheapest;
            }
        }
        return cost[0][n];
    }
};
