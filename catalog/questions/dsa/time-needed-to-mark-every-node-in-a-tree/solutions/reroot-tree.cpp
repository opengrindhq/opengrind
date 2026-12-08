#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> timeTaken(vector<vector<int>>& edges) {
        int n = edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> cost(n), parent(n, -1), order;
        for (int v = 0; v < n; v++) cost[v] = (v % 2) ? 1 : 2;
        vector<bool> seen(n, false);
        vector<int> todo = {0};
        seen[0] = true;
        while (!todo.empty()) {
            int v = todo.back();
            todo.pop_back();
            order.push_back(v);
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    todo.push_back(w);
                }
            }
        }
        vector<int> down(n, 0), up(n, 0);
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx], p = parent[v];
            if (p >= 0) down[p] = max(down[p], cost[v] + down[v]);
        }
        for (int v : order) {
            int best = 0, second = 0, bestChild = -1;
            for (int c : adj[v]) {
                if (c == parent[v]) continue;
                int val = cost[c] + down[c];
                if (val > best) {
                    second = best;
                    best = val;
                    bestChild = c;
                } else if (val > second) {
                    second = val;
                }
            }
            for (int c : adj[v]) {
                if (c == parent[v]) continue;
                int other = (c == bestChild) ? second : best;
                up[c] = cost[v] + max(up[v], other);
            }
        }
        vector<int> times(n);
        for (int v = 0; v < n; v++) times[v] = max(down[v], up[v]);
        return times;
    }
};
