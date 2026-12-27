#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Graph {
    int n;
    vector<vector<pair<int, int>>> out;  // out[u]: (end, cost) for each edge leaving u

public:
    Graph(int n, vector<vector<int>>& edges) : n(n), out(n) {
        for (auto& edge : edges) addEdge(edge);
    }

    void addEdge(vector<int>& edge) {
        int start = edge[0], end = edge[1], cost = edge[2];
        out[start].push_back({end, cost});
    }

    int shortestPath(int node1, int node2) {
        const long long INF = LLONG_MAX / 4;
        vector<long long> dist(n, INF);
        vector<bool> settled(n, false);
        dist[node1] = 0;
        for (int round = 0; round < n; round++) {
            int u = -1;
            for (int v = 0; v < n; v++) {
                if (!settled[v] && dist[v] < INF && (u == -1 || dist[v] < dist[u])) u = v;
            }
            if (u == -1) break;
            settled[u] = true;
            for (auto& [v, cost] : out[u]) {
                long long through = dist[u] + cost;  // the cost of reaching v by way of u
                if (through < dist[v]) dist[v] = through;
            }
        }
        return dist[node2] < INF ? (int)dist[node2] : -1;
    }
};
