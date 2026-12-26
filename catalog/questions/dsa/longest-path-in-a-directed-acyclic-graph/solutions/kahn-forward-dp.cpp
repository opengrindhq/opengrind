#include <algorithm>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPath(int vertices, vector<vector<int>>& edges, int source) {
        vector<vector<int>> adj(vertices);
        vector<int> indegree(vertices, 0);
        for (auto& e : edges) {
            adj[e[0]].push_back(e[1]);
            indegree[e[1]]++;
        }
        std::queue<int> queue;
        for (int v = 0; v < vertices; v++)
            if (indegree[v] == 0) queue.push(v);
        vector<int> order;
        while (!queue.empty()) {
            int v = queue.front();
            queue.pop();
            order.push_back(v);
            for (int w : adj[v])
                if (--indegree[w] == 0) queue.push(w);
        }
        vector<int> dist(vertices, -1);
        dist[source] = 0;
        for (int v : order) {
            if (dist[v] < 0) continue;
            for (int w : adj[v]) {
                int candidate = dist[v] + 1;
                dist[w] = max(dist[w], candidate);
            }
        }
        return *max_element(dist.begin(), dist.end());
    }
};
