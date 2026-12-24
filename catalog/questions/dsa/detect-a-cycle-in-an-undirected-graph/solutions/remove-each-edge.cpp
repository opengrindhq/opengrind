#include <vector>
using namespace std;

class Solution {
public:
    bool hasCycle(vector<vector<int>>& adj) {
        int n = adj.size();
        // Each edge once: adj lists it from both of its ends.
        vector<pair<int, int>> edges;
        for (int u = 0; u < n; u++) {
            for (int v : adj[u]) {
                if (u < v) edges.push_back({u, v});
            }
        }
        for (auto& edge : edges) {
            int a = edge.first;
            int b = edge.second;
            // Search from a without using the edge a-b.
            vector<bool> seen(n, false);
            seen[a] = true;
            vector<int> found = {a};
            size_t head = 0;
            while (head < found.size()) {
                int u = found[head];
                head++;
                for (int v : adj[u]) {
                    // Skip the edge taken out. From b it only leads back to a, which is seen already.
                    if (u == a && v == b) continue;
                    if (!seen[v]) {
                        seen[v] = true;
                        found.push_back(v);
                    }
                }
            }
            bool joined = seen[b];
            if (joined) return true;
        }
        return false;
    }
};
