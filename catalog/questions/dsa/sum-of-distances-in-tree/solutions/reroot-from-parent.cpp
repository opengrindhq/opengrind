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

        // size[u] is the number of nodes in the subtree under u.
        vector<int> size(n, 1);
        for (int i = n - 1; i >= 1; i--) {
            int u = order[i];
            size[parent[u]] += size[u];
        }

        vector<int> answer(n, 0);
        for (int d : depth) answer[0] += d;
        for (int i = 1; i < n; i++) {
            int u = order[i];
            answer[u] = answer[parent[u]] + n - 2 * size[u];
        }
        return answer;
    }
};
