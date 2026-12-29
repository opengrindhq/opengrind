#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int collectCoins(vector<int>& coins, vector<vector<int>>& edges) {
        int n = coins.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        int best = 2 * n;
        for (int start = 0; start < n; start++) {
            vector<int> dist(n, 0), parent(n, -1);
            vector<int> order{start};
            int last = start;
            for (size_t i = 0; i < order.size(); i++) {
                int node = order[i];
                if (coins[node]) last = node;  // nearest nodes come first, so this ends on a farthest coin
                for (int near : adj[node]) {
                    if (near != parent[node]) {
                        parent[near] = node;
                        dist[near] = dist[node] + 1;
                        order.push_back(near);
                    }
                }
            }
            // An edge is needed when a coin lies past it, seen from start.
            vector<int> hasCoin = coins;
            int needed = 0;
            for (int i = n - 1; i > 0; i--) {  // farthest first, without the start
                int node = order[i];
                if (hasCoin[node]) {
                    needed++;
                    hasCoin[parent[node]] = 1;
                }
            }
            int once = dist[last];
            int moves = 2 * needed - once;
            best = min(best, moves);
        }
        return best;
    }
};
