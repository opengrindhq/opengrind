#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> breadthFirstOrder(vector<vector<int>>& adj) {
        vector<int> order = {0};
        for (size_t i = 0; i < order.size(); i++) {
            int u = order[i];
            for (int v : adj[u]) {
                if (find(order.begin(), order.end(), v) == order.end()) {
                    order.push_back(v);
                }
            }
        }
        return order;
    }
};
