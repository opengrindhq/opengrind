#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int collectTheCoins(vector<int>& coins, vector<vector<int>>& edges) {
        int n = coins.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        int best = 2 * (n - 1);
        for (int start = 0; start < n; start++) {
            // List each vertex with its parent, outward from start, so a vertex comes after its parent.
            vector<pair<int, int>> order = {{start, -1}};
            for (size_t i = 0; i < order.size(); i++) {
                auto [v, parent] = order[i];
                for (int u : adj[v]) {
                    if (u != parent) order.push_back({u, v});
                }
            }
            // below[v]: edges from v out to the farthest coin past it, or a negative number when there is none.
            vector<int> below(n, -n);
            for (int v = 0; v < n; v++) {
                if (coins[v] == 1) below[v] = 0;
            }
            for (int i = n - 1; i > 0; i--) {
                auto [v, parent] = order[i];
                below[parent] = max(below[parent], below[v] + 1);
            }
            // When that coin is two or more edges past v, it can't be collected from v's parent: step onto v.
            vector<int> walked;
            for (int i = 1; i < n; i++) {
                int v = order[i].first;
                if (below[v] >= 2) walked.push_back(v);
            }
            int moves = 2 * (int)walked.size();
            best = min(best, moves);
        }
        return best;
    }
};
