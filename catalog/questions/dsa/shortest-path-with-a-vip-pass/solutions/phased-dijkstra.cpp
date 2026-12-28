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
        // phase 0: pass unused; 1: just used, on the step into this city, so leaving it costs double; 2: pass spent
        const long long INF = 1LL << 62;
        vector<vector<long long>> best(n, vector<long long>(3, INF));
        best[src][0] = 0;
        priority_queue<tuple<long long, int, int>, vector<tuple<long long, int, int>>, greater<tuple<long long, int, int>>> pq;
        pq.push(make_tuple(0LL, src, 0));
        while (!pq.empty()) {
            long long d = get<0>(pq.top());
            int u = get<1>(pq.top());
            int phase = get<2>(pq.top());
            pq.pop();
            if (d > best[u][phase]) continue;
            if (u == dst) return (int)d;
            // each move: the phase in the next city, and what leaving this one costs
            vector<pair<int, long long>> moves;
            if (phase == 0) {
                moves = {{0, cost[u]}, {1, 0}};
            } else if (phase == 1) {
                moves = {{2, 2LL * cost[u]}};
            } else {
                moves = {{2, cost[u]}};
            }
            for (auto &road : adj[u]) {
                int v = road.first;
                long long toll = road.second;
                for (auto &move : moves) {
                    int nxt = move.first;
                    long long leave = move.second;
                    long long nd = d + leave + toll;
                    if (nd < best[v][nxt]) {
                        best[v][nxt] = nd;
                        pq.push(make_tuple(nd, v, nxt));
                    }
                }
            }
        }
        return -1;
    }
};
