#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sumOfDistancesInTree(int n, vector<vector<int>>& edges) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Walk the tree from node 0, level by level, so no recursion is needed.
        vector<int> parent(n, -1), depth(n, 0), order;
        vector<bool> seen(n, false);
        seen[0] = true;
        order.push_back(0);
        for (size_t i = 0; i < order.size(); i++) {
            int u = order[i];
            for (int v : adj[u]) {
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    depth[v] = depth[u] + 1;
                    order.push_back(v);
                }
            }
        }

        // size[u] counts u and every node below it. Going backwards, u is complete before it is added to its parent.
        vector<int> size(n, 1);
        for (int i = n - 1; i >= 1; i--) {
            int u = order[i];
            int p = parent[u];
            size[p] += size[u];
        }

        vector<int> answer(n, 0);
        for (int d : depth) answer[0] += d;
        for (int i = 1; i < n; i++) {
            int u = order[i];
            // Crossing the edge from p to u brings u's side one step closer and takes every other node one step further.
            int p = parent[u];
            int closer = size[u];
            int further = n - closer;
            answer[u] = answer[p] + further - closer;
        }
        return answer;
    }
};
