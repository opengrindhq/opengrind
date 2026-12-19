#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool validTree(int n, vector<vector<int>>& edges) {
        if ((int)edges.size() != n - 1) {
            return false;
        }
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            int a = e[0], b = e[1];
            adj[a].push_back(b);
            adj[b].push_back(a);
        }
        for (int start = 0; start < n; start++) {
            unordered_set<int> seen = {start};
            vector<int> stack = {start};
            int count = 1;
            while (!stack.empty()) {
                int u = stack.back();
                stack.pop_back();
                for (int v : adj[u]) {
                    if (!seen.count(v)) {
                        seen.insert(v);
                        count++;
                        stack.push_back(v);
                    }
                }
            }
            if (count != n) {
                return false;
            }
        }
        return true;
    }
};
