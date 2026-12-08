#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int maxEdgeAfterRemoval(int node_count, vector<int>& from_nodes, vector<int>& to_nodes, vector<int>& weights, int removed) {
        int best = 0;
        for (size_t i = 0; i < weights.size(); i++) {
            if (from_nodes[i] != removed && to_nodes[i] != removed) best = max(best, weights[i]);
        }
        return best;
    }
};
