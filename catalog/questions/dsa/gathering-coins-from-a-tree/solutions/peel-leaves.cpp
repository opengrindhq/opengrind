#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int collectTheCoins(vector<int>& coins, vector<vector<int>>& edges) {
        int n = coins.size();
        if (count(coins.begin(), coins.end(), 1) == 0) return 0;
        vector<vector<int>> adj(n);
        vector<int> deg(n, 0);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
            deg[e[0]]++;
            deg[e[1]]++;
        }
        vector<bool> removed(n, false);
        int remaining = n;
        // Strip leaves that hold no coin, again and again, until every leaf holds one.
        vector<int> leaves;
        for (int v = 0; v < n; v++) {
            if (deg[v] == 1 && coins[v] == 0) leaves.push_back(v);
        }
        int waiting = leaves.size();
        while (waiting > 0) {
            int v = leaves.back();
            leaves.pop_back();
            removed[v] = true;
            remaining--;
            for (int u : adj[v]) {
                if (!removed[u]) {
                    deg[u]--;
                    if (deg[u] == 1 && coins[u] == 0) leaves.push_back(u);
                }
            }
            waiting = leaves.size();
        }
        // Two more layers of leaves can go: their coins are collected from reach = 1, then 2 edges away.
        vector<int> layer;
        for (int v = 0; v < n; v++) {
            if (!removed[v] && deg[v] <= 1) layer.push_back(v);
        }
        for (int reach = 1; reach <= 2; reach++) {
            vector<int> next;
            for (int v : layer) {
                removed[v] = true;
                remaining--;
                for (int u : adj[v]) {
                    if (!removed[u]) {
                        deg[u]--;
                        if (deg[u] == 1) next.push_back(u);
                    }
                }
            }
            layer = next;
        }
        int edgesLeft = max(0, remaining - 1);
        return 2 * edgesLeft;
    }
};
