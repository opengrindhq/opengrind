#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int cheapestRouteCost(vector<int>& start, vector<int>& goal, vector<vector<int>>& shortcuts) {
        // Key points: the start, the goal, then the two ends of each shortcut in turn.
        vector<vector<int>> points = {start, goal};
        for (auto& road : shortcuts) {
            points.push_back({road[0], road[1]});
            points.push_back({road[2], road[3]});
        }
        int m = points.size();
        const long long INF = 1000000000000000000LL;
        vector<long long> best(m, INF);
        vector<bool> settled(m, false);
        best[0] = 0;
        for (int step = 0; step < m; step++) {
            int u = -1;
            for (int v = 0; v < m; v++) {
                if (!settled[v] && (u == -1 || best[v] < best[u])) u = v;
            }
            settled[u] = true;
            int x = points[u][0], y = points[u][1];
            long long cost = best[u];
            for (int v = 0; v < m; v++) {
                best[v] = min(best[v], cost + abs(points[v][0] - x) + abs(points[v][1] - y));
            }
            // Index 2, 4, 6 and so on is the start of a shortcut, and its end is the next index.
            if (u >= 2 && u % 2 == 0) {
                long long ride = cost + shortcuts[(u - 2) / 2][4];
                best[u + 1] = min(best[u + 1], ride);
            }
        }
        return (int)best[1];
    }
};
