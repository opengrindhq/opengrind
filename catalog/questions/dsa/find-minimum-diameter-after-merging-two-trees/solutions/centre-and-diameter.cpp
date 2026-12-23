#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDiameterAfterMerge(vector<vector<int>>& edges1, vector<vector<int>>& edges2) {
        int d1 = diameter(edges1);
        int d2 = diameter(edges2);
        // A centre of a tree is half its diameter, rounded up, from its farthest node.
        int reach1 = (d1 + 1) / 2;
        int reach2 = (d2 + 1) / 2;
        int across = reach1 + 1 + reach2;
        return max({d1, d2, across});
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
        int away = dist[far];
        return {far, away};
    }

    int diameter(const vector<vector<int>>& edges) {
        vector<vector<int>> adj = neighbours(edges);
        int end = farthest(adj, 0).first;
        return farthest(adj, end).second;
    }
};
