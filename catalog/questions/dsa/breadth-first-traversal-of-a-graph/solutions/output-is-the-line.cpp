#include <vector>
using namespace std;

class Solution {
public:
    vector<int> breadthFirstOrder(vector<vector<int>>& adj) {
        vector<bool> seen(adj.size(), false);
        seen[0] = true;
        vector<int> order = {0};
        for (size_t i = 0; i < order.size(); i++) {
            for (int v : adj[order[i]]) {
                if (!seen[v]) {
                    seen[v] = true;
                    order.push_back(v);
                }
            }
        }
        return order;
    }
};
