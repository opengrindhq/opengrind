#include <vector>
using namespace std;

class Solution {
public:
    bool hasCycle(vector<vector<int>>& adj) {
        int n = adj.size();
        vector<bool> seen(n, false);
        vector<int> parent(n, -1);
        for (int start = 0; start < n; start++) {
            if (seen[start]) continue;
            seen[start] = true;
            vector<int> stack = {start};
            while (!stack.empty()) {
                int u = stack.back();
                stack.pop_back();
                for (int v : adj[u]) {
                    if (!seen[v]) {
                        seen[v] = true;
                        parent[v] = u;
                        stack.push_back(v);
                    } else if (v != parent[u]) {
                        return true;
                    }
                }
            }
        }
        return false;
    }
};
