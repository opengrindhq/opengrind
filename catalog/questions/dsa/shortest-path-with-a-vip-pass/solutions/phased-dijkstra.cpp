#include <functional>
#include <queue>
#include <tuple>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& cost, vector<int>& roads, int src, int dst) {
        int n = cost.size();
        vector<vector<pair<int, int>>> adj(n);
        for (size_t k = 0; k + 2 < roads.size(); k += 3) {
            adj[roads[k]].push_back({roads[k + 1], roads[k + 2]});
            adj[roads[k + 1]].push_back({roads[k], roads[k + 2]});
        }
        const long long INF = 1LL << 62;
        vector<vector<long long>> best(n, vector<long long>(3, INF));
        best[src][0] = 0;
        priority_queue<tuple<long long, int, int>, vector<tuple<long long, int, int>>, greater<tuple<long long, int, int>>> pq;
        pq.push(make_tuple(0LL, src, 0));
        auto relax = [&](int v, int p, long long nd) {
            if (nd < best[v][p]) {
                best[v][p] = nd;
                pq.push(make_tuple(nd, v, p));
            }
        };
        while (!pq.empty()) {
            long long d = get<0>(pq.top());
            int u = get<1>(pq.top());
            int phase = get<2>(pq.top());
            pq.pop();
            if (d > best[u][phase]) continue;
            if (u == dst) return (int)d;
            for (auto &e : adj[u]) {
                int v = e.first;
                long long toll = e.second;
                if (phase == 0) {
                    relax(v, 0, d + cost[u] + toll);
                    relax(v, 1, d + toll);
                } else if (phase == 1) {
                    relax(v, 2, d + 2LL * cost[u] + toll);
                } else {
                    relax(v, 2, d + cost[u] + toll);
                }
            }
        }
        return -1;
    }
};
