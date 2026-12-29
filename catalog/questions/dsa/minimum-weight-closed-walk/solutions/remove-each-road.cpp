#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minClosedWalk(int n, vector<vector<int>>& roads) {
        vector<vector<pair<int, int>>> adj(n);
        for (int i = 0; i < (int)roads.size(); i++) {
            adj[roads[i][0]].push_back({roads[i][1], i});
            adj[roads[i][1]].push_back({roads[i][0], i});
        }
        const long long INF = 1000000000000000000LL;
        long long best = -1;
        for (int skip = 0; skip < (int)roads.size(); skip++) {
            int u = roads[skip][0], v = roads[skip][1], w = roads[skip][2];
            vector<long long> dist(n, INF);
            dist[u] = 0;
            priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> heap;
            heap.push({0, u});
            while (!heap.empty()) {
                auto top = heap.top();
                heap.pop();
                long long d = top.first;
                int x = top.second;
                if (d > dist[x]) continue;
                for (auto &e : adj[x]) {
                    int y = e.first, i = e.second;
                    int cost = roads[i][2];
                    if (i != skip && d + cost < dist[y]) {
                        dist[y] = d + cost;
                        heap.push({dist[y], y});
                    }
                }
            }
            long long wayBack = dist[v];
            long long total = w + wayBack;
            if (wayBack < INF && (best == -1 || total < best)) best = total;
        }
        return (int)best;
    }
};
