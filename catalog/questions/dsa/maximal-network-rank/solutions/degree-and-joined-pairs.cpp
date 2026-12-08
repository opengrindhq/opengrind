#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int maximalNetworkRank(int n, vector<vector<int>>& roads) {
        vector<int> degree(n, 0);
        set<pair<int, int>> joined;
        for (auto& road : roads) {
            int a = road[0], b = road[1];
            degree[a]++;
            degree[b]++;
            joined.insert({min(a, b), max(a, b)});
        }
        int best = 0;
        for (int x = 0; x < n; x++) {
            for (int y = x + 1; y < n; y++) {
                int rank = degree[x] + degree[y];
                if (joined.count({x, y})) rank--;  // the shared road is counted once
                best = max(best, rank);
            }
        }
        return best;
    }
};
