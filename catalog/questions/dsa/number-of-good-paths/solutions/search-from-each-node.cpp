#include <vector>
using namespace std;

class Solution {
public:
    int numberOfGoodPaths(vector<int>& vals, vector<vector<int>>& edges) {
        int n = vals.size();
        vector<vector<int>> adj(n);
        for (const vector<int>& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Every single node counts. Each pair of equal nodes is counted once, from the end with the smaller index.
        int total = n;
        for (int start = 0; start < n; start++) {
            int limit = vals[start];
            vector<int> partners;
            vector<bool> seen(n, false);
            seen[start] = true;
            vector<int> stack = {start};
            while (!stack.empty()) {
                int u = stack.back();
                stack.pop_back();
                if (u > start && vals[u] == limit) partners.push_back(u);
                for (int v : adj[u]) {
                    // Never enter a node bigger than the start: a path through it can't be good.
                    if (!seen[v] && vals[v] <= limit) {
                        seen[v] = true;
                        stack.push_back(v);
                    }
                }
            }
            total += partners.size();
        }
        return total;
    }
};
