#include <vector>
using namespace std;

class Solution {
public:
    int countNodes(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n, -1), order = {0};
        vector<bool> seen(n, false);
        seen[0] = true;
        for (size_t i = 0; i < order.size(); i++) {
            int u = order[i];
            for (int v : adj[u]) {
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    order.push_back(v);
                }
            }
        }
        vector<int> children(n, 0);
        for (int v = 1; v < n; v++) children[parent[v]]++;
        int count = 0;
        for (int v = 1; v < n; v++) {
            int mine = children[v];
            int above = children[parent[v]];
            if (mine > above) count++;
        }
        return count;
    }
};
