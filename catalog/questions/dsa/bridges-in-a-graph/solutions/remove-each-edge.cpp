#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findBridges(int n, vector<vector<int>>& edges) {
        vector<vector<int>> found;
        for (int skip = 0; skip < (int)edges.size(); skip++) {
            vector<vector<int>> adj(n);
            for (int idx = 0; idx < (int)edges.size(); idx++) {
                if (idx != skip) {
                    int a = edges[idx][0], b = edges[idx][1];
                    adj[a].push_back(b);
                    adj[b].push_back(a);
                }
            }
            vector<bool> seen(n, false);
            seen[0] = true;
            vector<int> stack = {0};
            while (!stack.empty()) {
                int v = stack.back();
                stack.pop_back();
                for (int to : adj[v]) {
                    if (!seen[to]) {
                        seen[to] = true;
                        stack.push_back(to);
                    }
                }
            }
            vector<int> reached;
            for (int v = 0; v < n; v++) {
                if (seen[v]) reached.push_back(v);
            }
            int a = edges[skip][0], b = edges[skip][1];
            if ((int)reached.size() < n) {
                found.push_back({min(a, b), max(a, b)});
            }
        }
        sort(found.begin(), found.end());
        return found;
    }
};
