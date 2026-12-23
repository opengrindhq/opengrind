#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topologicalOrder(vector<vector<int>>& adj) {
        int n = adj.size();
        vector<int> inCount(n, 0);
        for (const auto& targets : adj)
            for (int v : targets) inCount[v]++;
        vector<int> order;  // the part from head on is the queue of free nodes
        for (int u = 0; u < n; u++)
            if (inCount[u] == 0) order.push_back(u);
        for (size_t head = 0; head < order.size(); head++) {
            int u = order[head];
            for (int v : adj[u])
                if (--inCount[v] == 0) order.push_back(v);
        }
        return order;
    }
};
