#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> placedCoins(vector<vector<int>>& edges, vector<int>& cost) {
        int n = cost.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n, -1), order, subtreeSize(n, 1);
        vector<bool> seen(n, false);
        vector<int> todo = {0};
        seen[0] = true;
        while (!todo.empty()) {
            int v = todo.back();
            todo.pop_back();
            order.push_back(v);
            for (int w : adj[v]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    todo.push_back(w);
                }
            }
        }
        vector<vector<int>> top(n), low(n);
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            set<int> pool = {v};
            for (int w : adj[v]) {
                if (w != parent[v]) {
                    subtreeSize[v] += subtreeSize[w];
                    pool.insert(top[w].begin(), top[w].end());
                    pool.insert(low[w].begin(), low[w].end());
                }
            }
            vector<int> ranked(pool.begin(), pool.end());
            sort(ranked.begin(), ranked.end(), [&](int a, int b) { return cost[a] < cost[b]; });
            int m = ranked.size();
            low[v].assign(ranked.begin(), ranked.begin() + min(2, m));
            top[v].assign(ranked.end() - min(3, m), ranked.end());
        }
        vector<long long> coins(n, 1);
        for (int v = 0; v < n; v++) {
            if (subtreeSize[v] < 3) continue;
            vector<int>& hi = top[v];
            vector<int>& lo = low[v];
            long long third = cost[hi[0]], second = cost[hi[1]], largest = cost[hi[2]];
            long long smallest = cost[lo[0]], nextSmallest = cost[lo[1]];
            long long productTop = largest * second * third;
            long long productMixed = largest * smallest * nextSmallest;
            coins[v] = max(0LL, max(productTop, productMixed));
        }
        return coins;
    }
};
