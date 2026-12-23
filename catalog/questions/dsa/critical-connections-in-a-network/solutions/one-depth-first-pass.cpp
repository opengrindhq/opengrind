#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> criticalConnections(int n, vector<vector<int>>& connections) {
        vector<vector<int>> graph(n);
        for (auto& c : connections) {
            graph[c[0]].push_back(c[1]);
            graph[c[1]].push_back(c[0]);
        }
        vector<int> disc(n, -1), parent(n, -1), nextIndex(n, 0);
        vector<vector<int>> bridges;
        int clock = 0;
        disc[0] = clock++;
        vector<int> low = disc;
        // An explicit stack instead of recursion, so long lines of servers cannot overflow.
        vector<int> stack = {0};
        while (!stack.empty()) {
            int u = stack.back();
            if (nextIndex[u] < (int)graph[u].size()) {
                int v = graph[u][nextIndex[u]++];
                if (disc[v] == -1) {
                    parent[v] = u;
                    stack.push_back(v);
                    disc[v] = low[v] = clock++;
                } else if (v != parent[u]) {
                    low[u] = min(low[u], disc[v]);
                }
            } else {
                stack.pop_back();
                int p = parent[u];
                if (p != -1) {
                    if (low[u] > disc[p]) {
                        bridges.push_back({p, u});
                    }
                    low[p] = min(low[p], low[u]);
                }
            }
        }
        return bridges;
    }
};
