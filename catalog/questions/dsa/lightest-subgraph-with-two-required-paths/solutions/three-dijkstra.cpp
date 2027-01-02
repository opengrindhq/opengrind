#include <algorithm>
#include <functional>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

const long long INF = 1LL << 62;

class Solution {
    static vector<long long> dijkstra(const vector<vector<pair<int, long long>>>& graph, int start) {
        vector<long long> dist(graph.size(), INF);
        dist[start] = 0;
        priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
        heap.push({0, start});
        while (!heap.empty()) {
            pair<long long, int> top = heap.top();
            heap.pop();
            long long d = top.first;
            int u = top.second;
            if (d > dist[u]) continue;
            for (const auto& edge : graph[u]) {
                long long nd = d + edge.second;
                if (nd < dist[edge.first]) {
                    dist[edge.first] = nd;
                    heap.push({nd, edge.first});
                }
            }
        }
        return dist;
    }

public:
    long long minimumWeight(int n, vector<vector<int>>& edges, int src1, int src2, int dest) {
        vector<vector<pair<int, long long>>> forward(n), backward(n);
        for (auto& e : edges) {
            forward[e[0]].push_back({e[1], e[2]});
            backward[e[1]].push_back({e[0], e[2]});
        }
        vector<long long> fromSrc1 = dijkstra(forward, src1);
        vector<long long> fromSrc2 = dijkstra(forward, src2);
        vector<long long> toDest = dijkstra(backward, dest);
        long long best = INF;
        for (int v = 0; v < n; v++)
            if (fromSrc1[v] < INF && fromSrc2[v] < INF && toDest[v] < INF) {
                long long total = fromSrc1[v] + fromSrc2[v] + toDest[v];
                best = min(best, total);
            }
        return best < INF ? best : -1;
    }
};
