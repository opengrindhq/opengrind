#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int maximalNetworkRank(int n, vector<vector<int>>& roads) {
        vector<int> degree(n, 0);
        unordered_set<int> joined;  // a pair is kept as one number: smaller city * n + larger city
        for (auto& road : roads) {
            int a = road[0], b = road[1];
            degree[a]++;
            degree[b]++;
            joined.insert(min(a, b) * n + max(a, b));
        }
        int best = 0;
        for (int x = 0; x < n; x++) {
            for (int y = x + 1; y < n; y++) {
                int pair = x * n + y;
                int total = degree[x] + degree[y];
                int shared = joined.count(pair) ? 1 : 0;
                int rank = total - shared;  // the shared road was counted at both ends
                best = max(best, rank);
            }
        }
        return best;
    }
};
