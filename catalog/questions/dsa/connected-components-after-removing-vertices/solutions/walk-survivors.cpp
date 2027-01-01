#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> componentsAfterRemoval(int n, vector<vector<int>>& edges, vector<int>& invaders) {
        vector<bool> gone(n, false);
        for (int v : invaders) gone[v] = true;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            if (!gone[e[0]] && !gone[e[1]]) {
                adj[e[0]].push_back(e[1]);
                adj[e[1]].push_back(e[0]);
            }
        }
        vector<bool> seen(n, false);
        vector<vector<int>> result;
        for (int start = 0; start < n; start++) {
            if (gone[start] || seen[start]) continue;
            seen[start] = true;
            vector<int> stack{start}, group;
            while (!stack.empty()) {
                int x = stack.back();
                stack.pop_back();
                group.push_back(x);
                for (int y : adj[x]) {
                    if (!seen[y]) {
                        seen[y] = true;
                        stack.push_back(y);
                    }
                }
            }
            sort(group.begin(), group.end());
            result.push_back(group);
        }
        return result;
    }
};
