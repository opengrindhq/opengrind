#include <vector>
#include <algorithm>
#include <queue>
using namespace std;

class Solution {
public:
    int minimumDiameterAfterMerge(vector<vector<int>>& edges1, vector<vector<int>>& edges2) {
        int d1 = diameter(edges1), d2 = diameter(edges2);
        return max({d1, d2, (d1 + 1) / 2 + (d2 + 1) / 2 + 1});
    }

private:
    int diameter(vector<vector<int>>& edges) {
        int n = edges.size() + 1;
        vector<vector<int>> adj(n);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            adj[e[1]].push_back(e[0]);
        }
        auto farthest = [&](int src, int& dist_out) {
            vector<int> dist(n, -1);
            dist[src] = 0;
            queue<int> q;
            q.push(src);
            int last = src;
            while (!q.empty()) {
                int u = q.front();
                q.pop();
                last = u;
                for (int v : adj[u]) {
                    if (dist[v] < 0) {
                        dist[v] = dist[u] + 1;
                        q.push(v);
                    }
                }
            }
            dist_out = dist[last];
            return last;
        };
        int d = 0;
        int a = farthest(0, d);
        farthest(a, d);
        return d;
    }
};
