#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> eventualSafeNodes(vector<vector<int>>& graph) {
        int n = graph.size();
        // incoming[v] lists the nodes with an arrow to v. pending[u] counts the arrows out of u
        // that still lead to nodes not yet known to be safe.
        vector<vector<int>> incoming(n);
        vector<int> pending(n);
        for (int u = 0; u < n; u++) {
            pending[u] = graph[u].size();
            for (int target : graph[u]) incoming[target].push_back(u);
        }
        queue<int> ready;
        for (int u = 0; u < n; u++) {
            if (pending[u] == 0) ready.push(u);
        }
        vector<bool> safe(n, false);
        while (!ready.empty()) {
            int v = ready.front();
            ready.pop();
            safe[v] = true;
            for (int u : incoming[v]) {
                if (--pending[u] == 0) ready.push(u);
            }
        }
        vector<int> result;
        for (int u = 0; u < n; u++) {
            if (safe[u]) result.push_back(u);
        }
        return result;
    }
};
