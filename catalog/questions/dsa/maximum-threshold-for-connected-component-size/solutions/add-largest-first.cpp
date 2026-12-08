#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int maxThreshold(vector<int>& sizes, vector<vector<int>>& edges, int k) {
        int n = sizes.size();
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        vector<int> parent(n), group(n, 1);
        iota(parent.begin(), parent.end(), 0);
        vector<bool> added(n, false);
        auto root = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return sizes[a] > sizes[b]; });
        for (int v : order) {
            added[v] = true;
            for (int w : adj[v]) {
                if (!added[w]) continue;
                int a = root(v), b = root(w);
                if (a == b) continue;
                if (group[a] < group[b]) swap(a, b);
                parent[b] = a;
                group[a] += group[b];
            }
            if (group[root(v)] >= k) return sizes[v];
        }
        return -1;
    }
};
