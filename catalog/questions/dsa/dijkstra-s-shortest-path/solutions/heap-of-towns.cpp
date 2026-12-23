#include <functional>
#include <queue>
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
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        heap.push({0, source});
        while (!heap.empty()) {
            auto [d, u] = heap.top();
            heap.pop();
            // An older entry for this town is still in the heap; a shorter one was already handled.
            if (d > dist[u]) continue;
            for (auto [v, w] : graph[u]) {
                int arrival = d + w;
                if (arrival < dist[v]) {
                    dist[v] = arrival;
                    heap.push({arrival, v});
                }
            }
        }
        return dist;
    }
};
