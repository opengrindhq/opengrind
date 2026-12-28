#include <vector>
#include <utility>
using namespace std;

class Solution {
public:
    long long weightedTreeQuerySum(int n, vector<vector<int>>& edges, vector<vector<int>>& queries) {
        vector<vector<pair<int, int>>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back({e[1], e[2]});
            adj[e[1]].push_back({e[0], e[2]});
        }
        vector<vector<int>> children(n);
        vector<int> parent(n, -1), weight(n, 0), depth(n, 0);
        vector<long long> dist(n, 0);
        vector<int> pending = {0};
        while (!pending.empty()) {
            int u = pending.back();
            pending.pop_back();
            for (auto& [v, w] : adj[u]) {
                if (v != parent[u]) {
                    parent[v] = u;
                    weight[v] = w;
                    depth[v] = depth[u] + 1;
                    dist[v] = dist[u] + w;
                    children[u].push_back(v);
                    pending.push_back(v);
                }
            }
        }
        long long total = 0;
        for (auto& q : queries) {
            int kind = q[0], x = q[1], y = q[2], w = q[3];
            if (kind == 1) {
                int child = parent[x] == y ? x : y;
                long long change = w - weight[child];
                weight[child] = w;
                vector<int> below = {child};
                for (size_t i = 0; i < below.size(); i++) {
                    int node = below[i];
                    dist[node] += change;
                    for (int kid : children[node]) below.push_back(kid);
                }
            } else {
                int a = x, b = y;
                while (a != b) {
                    if (depth[a] >= depth[b]) a = parent[a];
                    else b = parent[b];
                }
                int meet = a;
                long long answer = dist[x] + dist[y] - 2 * dist[meet];
                total += answer;
            }
        }
        return total;
    }
};
