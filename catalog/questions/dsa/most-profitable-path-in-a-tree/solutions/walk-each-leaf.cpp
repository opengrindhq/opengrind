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
        // Outward from node 0, so every node knows its parent.
        vector<int> parent(n, -1), order;
        vector<bool> seen(n, false);
        seen[0] = true;
        order.push_back(0);
        for (size_t head = 0; head < order.size(); head++) {
            int v = order[head];
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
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
        bool found = false;
        int best = 0;
        for (int leaf = 1; leaf < n; leaf++) {
            if (adj[leaf].size() != 1) {
                continue;
            }
            // Climb from the leaf to node 0, then add Alice's shares in the order she walks.
            vector<int> path;
            for (int u = leaf; u != -1; u = parent[u]) {
                path.push_back(u);
            }
            reverse(path.begin(), path.end());
            int income = 0;
            for (int aliceTime = 0; aliceTime < (int)path.size(); aliceTime++) {
                v = path[aliceTime];
                int share = 0;
                if (bobTime[v] == -1 || aliceTime < bobTime[v]) {
                    share = amount[v];
                } else if (aliceTime == bobTime[v]) {
                    share = amount[v] / 2;
                }
                income += share;
            }
            best = found ? max(best, income) : income;
            found = true;
        }
        return best;
    }
};
