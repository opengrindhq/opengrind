#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> topologicalOrder(vector<vector<int>>& adj) {
        int n = adj.size();
        vector<int> unplaced;
        for (int u = 0; u < n; u++) unplaced.push_back(u);
        vector<int> order;
        while (!unplaced.empty()) {
            vector<bool> pointedAt(n, false);  // does an unplaced node point to this one?
            for (int u : unplaced)
                for (int v : adj[u]) pointedAt[v] = true;
            vector<int> held, free;
            for (int u : unplaced) (pointedAt[u] ? held : free).push_back(u);
            int node = free[0];  // with no cycles, some node is always free
            order.push_back(node);
            unplaced.erase(find(unplaced.begin(), unplaced.end(), node));
        }
        return order;
    }
};
