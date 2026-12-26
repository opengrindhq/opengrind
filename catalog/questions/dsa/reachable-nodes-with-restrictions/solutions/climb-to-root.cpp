#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int reachableNodes(int n, vector<vector<int>>& edges, vector<int>& restricted) {
        unordered_set<int> blocked(restricted.begin(), restricted.end());
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Find each node's parent with a search from node 0.
        vector<int> parent(n, -1);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> queue = {0};
        for (size_t i = 0; i < queue.size(); i++) {
            int node = queue[i];
            for (int nxt : adj[node]) {
                if (!seen[nxt]) {
                    seen[nxt] = true;
                    parent[nxt] = node;
                    queue.push_back(nxt);
                }
            }
        }

        int count = 0;
        for (int v = 0; v < n; v++) {
            // v is reachable when neither v nor any node above it is blocked.
            // path holds the nodes checked on this climb.
            int u = v;
            bool clear = true;
            vector<int> path;
            while (u != -1) {
                path.push_back(u);
                if (blocked.count(u)) {
                    clear = false;
                    break;
                }
                u = parent[u];
            }
            if (clear) count++;
        }
        return count;
    }
};
