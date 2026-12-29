#include <vector>
using namespace std;

class Solution {
public:
    int countGoodNodes(vector<vector<int>>& edges) {
        int n = (int)edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        vector<int> parent(n, -1), order, size(n, 1);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> todo = {0};
        while (!todo.empty()) {
            int node = todo.back();
            todo.pop_back();
            order.push_back(node);
            for (int nxt : adj[node]) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    todo.push_back(nxt);
                }
            }
        }

        for (int i = n - 1; i >= 0; i--) {
            int node = order[i];
            int above = parent[node];
            if (above >= 0) size[above] += size[node];
        }

        int good = 0;
        for (int node = 0; node < n; node++) {
            int first = -1;
            bool ok = true;
            for (int c : adj[node]) {
                if (c == parent[node]) continue;
                if (first < 0) {
                    first = size[c];
                } else if (size[c] != first) {
                    ok = false;
                    break;
                }
            }
            if (ok) good++;
        }
        return good;
    }
};
