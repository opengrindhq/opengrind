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
        // Walk outward from node 0, so every node is listed after its parent.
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
        // Read backwards, every node comes after all the nodes below it.
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            int p = parent[u];
            int below = size[u]; // complete: u and everything under it
            int rest = below % need;
            if (u != 0 && rest == 0) cuts++;
            if (p >= 0) size[p] += below;
        }
        return cuts == k - 1;
    }
};
