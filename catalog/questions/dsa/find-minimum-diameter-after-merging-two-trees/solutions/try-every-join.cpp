#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDiameterAfterMerge(vector<vector<int>>& edges1, vector<vector<int>>& edges2) {
        int n = edges1.size() + 1;
        int m = edges2.size() + 1;
        int best = n + m;  // longer than any path in the joined tree
        for (int u = 0; u < n; u++) {
            for (int v = 0; v < m; v++) {
                vector<vector<int>> merged = edges1;
                for (const auto& e : edges2) merged.push_back({e[0] + n, e[1] + n});
                merged.push_back({u, n + v});
                int d = diameter(merged);
                best = min(best, d);
            }
        }
        return best;
    }

private:
    vector<vector<int>> neighbours(const vector<vector<int>>& edges) {
        vector<vector<int>> adj(edges.size() + 1);
        for (const auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        return adj;
    }

    // A farthest node from src, and its distance.
    pair<int, int> farthest(const vector<vector<int>>& adj, int src) {
        vector<int> dist(adj.size(), -1);
        dist[src] = 0;
        vector<int> order = {src};
        for (size_t i = 0; i < order.size(); i++) {
            int u = order[i];
            for (int v : adj[u]) {
                if (dist[v] < 0) {
                    dist[v] = dist[u] + 1;
                    order.push_back(v);
                }
            }
        }
        int far = order.back();  // nodes join nearest first, so the last one is a farthest
        return {far, dist[far]};
    }

    int diameter(const vector<vector<int>>& edges) {
        vector<vector<int>> adj = neighbours(edges);
        int end = farthest(adj, 0).first;
        return farthest(adj, end).second;
    }
};
