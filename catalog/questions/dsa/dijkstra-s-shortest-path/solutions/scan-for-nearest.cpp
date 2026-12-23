#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> shortestDistances(int vertexCount, vector<vector<int>>& edges, int source) {
        const int INF = 1000000000;
        vector<vector<pair<int, int>>> graph(vertexCount);
        for (auto& e : edges) {
            graph[e[0]].push_back({e[1], e[2]});
            graph[e[1]].push_back({e[0], e[2]});
        }
        vector<int> dist(vertexCount, INF);
        dist[source] = 0;
        vector<bool> done(vertexCount, false);
        for (int round = 0; round < vertexCount; round++) {
            // Pick the nearest town not yet finished. Scanning every town each step is the slow part.
            int u = -1;
            for (int x = 0; x < vertexCount; x++) {
                if (!done[x] && dist[x] < INF && (u == -1 || dist[x] < dist[u])) u = x;
            }
            if (u == -1) break;
            done[u] = true;
            for (auto [v, w] : graph[u]) {
                int arrival = dist[u] + w;
                if (arrival < dist[v]) dist[v] = arrival;
            }
        }
        return dist;
    }
};
