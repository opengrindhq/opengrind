#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSearchCost(vector<int>& keys, vector<int>& freq) {
        int n = keys.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + freq[i];
        // cost[i][j] is the best cost for keys i .. j-1; an empty range costs 0.
        vector<vector<long long>> cost(n + 1, vector<long long>(n + 1, 0));
        for (int len = 1; len <= n; len++) {
            for (int i = 0; i + len <= n; i++) {
                int j = i + len;
                long long best = LLONG_MAX;
                for (int r = i; r < j; r++) best = min(best, cost[i][r] + cost[r + 1][j]);
                cost[i][j] = best + prefix[j] - prefix[i];
            }
        }
        return (int)cost[0][n];
    }
};
