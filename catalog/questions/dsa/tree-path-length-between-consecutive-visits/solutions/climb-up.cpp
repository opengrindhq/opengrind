#include <vector>
using namespace std;

class Solution {
public:
    long long totalTravel(int n, vector<vector<int>>& edges, vector<int>& battles) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }

        // Walk out from the root once, noting each node's parent and depth.
        vector<int> parent(n, 0), depth(n, 0);
        vector<bool> seen(n, false);
        seen[0] = true;
        vector<int> order{0};
        for (size_t i = 0; i < order.size(); i++) {
            int node = order[i];
            for (int near : adj[node]) {
                if (!seen[near]) {
                    seen[near] = true;
                    parent[near] = node;
                    depth[near] = depth[node] + 1;
                    order.push_back(near);
                }
            }
        }

        long long total = 0;
        int cur = 0;
        for (int b : battles) {
            int x = cur, y = b;
            int leg = 0;
            while (depth[x] > depth[y]) {
                x = parent[x];
                leg++;
            }
            while (depth[y] > depth[x]) {
                y = parent[y];
                leg++;
            }
            while (x != y) {
                x = parent[x];
                y = parent[y];
                leg += 2;
            }
            total += leg;
            cur = b;
        }
        return total;
    }
};
