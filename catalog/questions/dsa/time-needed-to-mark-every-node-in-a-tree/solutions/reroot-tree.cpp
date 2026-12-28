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
            int x = todo.back();
            todo.pop_back();
            order.push_back(x);
            for (int y : adj[x]) {
                if (!seen[y]) {
                    seen[y] = true;
                    parent[y] = x;
                    todo.push_back(y);
                }
            }
        }
        vector<int> down(n, 0), up(n, 0);
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx], p = parent[v];
            if (p >= 0) {
                int through = cost[v] + down[v];
                down[p] = max(down[p], through);
            }
        }
        for (int u : order) {
            int best = 0, second = 0, bestChild = -1;
            for (int c : adj[u]) {
                if (c == parent[u]) continue;
                int through = cost[c] + down[c];
                if (through > best) {
                    second = best;
                    best = through;
                    bestChild = c;
                } else if (through > second) {
                    second = through;
                }
            }
            for (int c : adj[u]) {
                if (c == parent[u]) continue;
                int other = (c == bestChild) ? second : best;
                int longer = max(up[u], other);
                up[c] = cost[u] + longer;
            }
        }
        vector<int> times(n);
        for (int v = 0; v < n; v++) times[v] = max(down[v], up[v]);
        return times;
    }
};
