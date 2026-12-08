#include <vector>
using namespace std;

class Solution {
public:
    bool canSplitEqual(vector<vector<int>>& adj, int k) {
        int n = adj.size();
        if (n % k != 0) return false;
        int need = n / k;
        vector<int> parent(n, -1), order, size(n, 1);
        vector<bool> seen(n, false);
        vector<int> todo = {0};
        seen[0] = true;
        while (!todo.empty()) {
            int u = todo.back();
            todo.pop_back();
            order.push_back(u);
            for (int v : adj[u]) {
                if (!seen[v]) {
                    seen[v] = true;
                    parent[v] = u;
                    todo.push_back(v);
                }
            }
        }
        int cuts = 0;
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            if (u != 0 && size[u] % need == 0) cuts++;
            if (parent[u] >= 0) size[parent[u]] += size[u];
        }
        return cuts == k - 1;
    }
};
