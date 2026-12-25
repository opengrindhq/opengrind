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
        // Parent of every vertex when the tree is rooted at 0.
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
        // paid marks the lower end of every edge that must be walked. The start is never marked.
        vector<bool> paid(n, false);
        int count = 0;
        for (int v = 0; v < n; v++) {
            if (hasApple[v]) {
                int u = v;
                while (u != 0) {
                    int child = u;
                    u = parent[child];
                    if (!paid[child]) {
                        paid[child] = true;
                        count++;
                    }
                }
            }
        }
        int seconds = 2 * count;
        return seconds;
    }
};
