#include <algorithm>
#include <array>
#include <climits>
#include <queue>
#include <tuple>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long shortestWithDiscount(int n, vector<vector<int>>& edges) {
        vector<vector<pair<int, int>>> adj(n + 1);
        for (auto& e : edges) adj[e[0]].push_back({e[1], e[2]});
        const long INF = LONG_MAX / 4;
        // dist[node][0]: coupon unused. dist[node][1]: coupon spent.
        vector<array<long, 2>> dist(n + 1, array<long, 2>{INF, INF});
        using State = tuple<long, int, int>;
        priority_queue<State, vector<State>, greater<State>> heap;
        dist[1][0] = 0;
        heap.push(State(0, 1, 0));
        while (!heap.empty()) {
            auto [d, u, used] = heap.top();
            heap.pop();
            if (d > dist[u][used]) continue;
            for (auto [v, w] : adj[u]) {
                long full = d + w;
                if (full < dist[v][used]) {
                    dist[v][used] = full;
                    heap.push(State(full, v, used));
                }
                long half = d + w / 2;
                if (used == 0 && half < dist[v][1]) {
                    dist[v][1] = half;
                    heap.push(State(half, v, 1));
                }
            }
        }
        return min(dist[n][0], dist[n][1]);
    }
};
