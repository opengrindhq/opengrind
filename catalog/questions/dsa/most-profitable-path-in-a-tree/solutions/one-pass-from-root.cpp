#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int mostProfitablePath(vector<vector<int>>& edges, int bob, vector<int>& amount) {
        int n = amount.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // Breadth-first from node 0: Alice reaches each node after depth[v] seconds.
        vector<int> parent(n, -1), depth(n, 0), order;
        vector<bool> seen(n, false);
        seen[0] = true;
        order.push_back(0);
        for (size_t head = 0; head < order.size(); head++) {
            int v = order[head];
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    order.push_back(w);
                }
            }
        }
        // Bob's time at each node on his walk to node 0. Other nodes never see him.
        vector<int> bobTime(n, -1);
        int v = bob, t = 0;
        bobTime[v] = t;
        while (v != 0) {
            v = parent[v];
            t++;
            bobTime[v] = t;
        }
        vector<long long> income(n, 0);
        bool found = false;
        long long best = 0;
        for (int u : order) {
            long long share;
            if (bobTime[u] == -1 || depth[u] < bobTime[u]) {
                share = amount[u];
            } else if (depth[u] == bobTime[u]) {
                share = amount[u] / 2;
            } else {
                share = 0;
            }
            long long above = parent[u] == -1 ? 0 : income[parent[u]];
            income[u] = above + share;
            if (u != 0 && adj[u].size() == 1) {
                if (!found || income[u] > best) {
                    best = income[u];
                }
                found = true;
            }
        }
        return (int)best;
    }
};
