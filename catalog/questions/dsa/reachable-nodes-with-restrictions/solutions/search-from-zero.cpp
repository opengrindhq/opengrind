#include <vector>
using namespace std;

class Solution {
public:
    int reachableNodes(int n, vector<vector<int>>& edges, vector<int>& restricted) {
        vector<bool> blocked(n, false);
        for (int r : restricted) blocked[r] = true;

        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> stack = {0};
        int count = 0;
        while (!stack.empty()) {
            int node = stack.back();
            stack.pop_back();
            count++;
            for (int nxt : adj[node]) {
                // A node is pushed once, and never if it is blocked.
                if (!seen[nxt] && !blocked[nxt]) {
                    seen[nxt] = true;
                    stack.push_back(nxt);
                }
            }
        }
        return count;
    }
};
