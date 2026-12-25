#include <vector>
using namespace std;

class Solution {
public:
    int minTime(int n, vector<vector<int>>& edges, vector<bool>& hasApple) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Breadth-first order from vertex 0: every vertex comes after its parent.
        vector<int> parent(n, -1), order = {0};
        vector<bool> seen(n, false);
        seen[0] = true;
        for (size_t i = 0; i < order.size(); i++) {
            int v = order[i];
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order.push_back(w);
                }
            }
        }
        // needed[v] is true when v or something beyond it holds an apple.
        vector<bool> needed(hasApple);
        int total = 0;
        for (int i = (int)order.size() - 1; i >= 0; i--) {
            int v = order[i];
            int p = parent[v];
            if (v != 0 && needed[v]) {
                total += 2;
                needed[p] = true;
            }
        }
        return total;
    }
};
