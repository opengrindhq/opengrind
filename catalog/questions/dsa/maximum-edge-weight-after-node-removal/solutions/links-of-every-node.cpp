#include <vector>
#include <algorithm>
#include <utility>
using namespace std;

class Solution {
public:
    int maxEdgeAfterRemoval(int node_count, vector<int>& from_nodes, vector<int>& to_nodes, vector<int>& weights, int removed) {
        vector<vector<pair<int, int>>> links(node_count);  // links[a] holds (b, w) for every edge a - b
        for (size_t i = 0; i < weights.size(); i++) {
            int u = from_nodes[i], v = to_nodes[i], w = weights[i];
            links[u].push_back({v, w});
            links[v].push_back({u, w});
        }

        int best = 0;
        for (int node = 0; node < node_count; node++) {
            if (node == removed) continue;
            for (auto& [other, w] : links[node]) {
                if (other != removed) best = max(best, w);
            }
        }
        return best;
    }
};
