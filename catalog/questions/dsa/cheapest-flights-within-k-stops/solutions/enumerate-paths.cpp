#include <utility>
#include <vector>
using namespace std;

class Solution {
    vector<vector<pair<int, int>>> graph;
    vector<bool> onPath;
    int dst = 0;
    int maxFlights = 0;
    int best = -1;

    void walk(int node, int cost, int used) {
        if (node == dst) {
            if (best == -1 || cost < best) best = cost;
            return;
        }
        if (used == maxFlights) return;
        for (const auto& [nxt, price] : graph[node]) {
            if (!onPath[nxt]) {
                onPath[nxt] = true;
                walk(nxt, cost + price, used + 1);
                onPath[nxt] = false;
            }
        }
    }

public:
    int findCheapestPrice(int n, vector<vector<int>>& flights, int src, int dst, int k) {
        graph.assign(n, {});
        for (const vector<int>& f : flights) graph[f[0]].push_back({f[1], f[2]});
        this->dst = dst;
        maxFlights = k + 1;  // k stops on the way, then the flight that lands at dst
        best = -1;
        onPath.assign(n, false);
        onPath[src] = true;
        walk(src, 0, 0);
        return best;
    }
};
