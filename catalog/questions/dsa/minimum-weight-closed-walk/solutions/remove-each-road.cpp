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
            int u = roads[skip][0], v = roads[skip][1];
            vector<long long> dist(n, INF);
            dist[u] = 0;
            priority_queue<pair<long long, int>, vector<pair<long long, int>>, greater<pair<long long, int>>> pq;
            pq.push({0, u});
            while (!pq.empty()) {
                auto top = pq.top();
                pq.pop();
                long long d = top.first;
                int x = top.second;
                if (d > dist[x]) continue;
                for (auto &e : adj[x]) {
                    if (e.second == skip) continue;
                    int y = e.first;
                    long long nd = d + roads[e.second][2];
                    if (nd < dist[y]) {
                        dist[y] = nd;
                        pq.push({nd, y});
                    }
                }
            }
            if (dist[v] < INF) {
                long long total = roads[skip][2] + dist[v];
                if (best == -1 || total < best) best = total;
            }
        }
        return (int)best;
    }
};
