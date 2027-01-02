#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxEdgeAfterRemoval(int node_count, vector<int>& from_nodes, vector<int>& to_nodes, vector<int>& weights, int removed) {
        int best = 0;
        for (size_t i = 0; i < weights.size(); i++) {
            int u = from_nodes[i], v = to_nodes[i], w = weights[i];
            bool gone = u == removed || v == removed;  // the removed node can be either end
            if (!gone) best = max(best, w);
        }
        return best;
    }
};
