#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTotalPrice(int n, vector<vector<int>>& edges, vector<int>& price, vector<vector<int>>& trips) {
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        // How many trips pass through each node, both ends included.
        vector<long long> count(n, 0);
        for (auto& t : trips) {
            vector<int> back(n, -2);  // -2: not reached yet; -1: the start
            back[t[0]] = -1;
            queue<int> q;
            q.push(t[0]);
            while (!q.empty()) {
                int u = q.front();
                q.pop();
                for (int w : adj[u]) {
                    if (back[w] == -2) {
                        back[w] = u;
                        q.push(w);
                    }
                }
            }
            for (int v = t[1]; v != -1; v = back[v]) count[v]++;
        }
        // Root the tree at 0 and visit children before parents.
        vector<int> parent(n, -1), order, stack = {0};
        vector<bool> seen(n, false);
        seen[0] = true;
        while (!stack.empty()) {
            int u = stack.back();
            stack.pop_back();
            order.push_back(u);
            for (int w : adj[u]) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = u;
                    stack.push_back(w);
                }
            }
        }
        // keep[u]: least total for u's subtree when u is not halved. halved[u]: the same when u is halved.
        vector<long long> keep(n, 0), halved(n, 0);
        for (int i = n - 1; i >= 0; i--) {
            int u = order[i];
            keep[u] = count[u] * price[u];
            halved[u] = count[u] * price[u] / 2;
            for (int w : adj[u]) {
                if (w != parent[u]) {
                    keep[u] += min(keep[w], halved[w]);
                    halved[u] += keep[w];
                }
            }
        }
        return (int)min(keep[0], halved[0]);
    }
};
