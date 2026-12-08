#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int cheapestRouteCost(vector<int>& start, vector<int>& goal, vector<vector<int>>& shortcuts) {
        vector<int> xs = {start[0], goal[0]};
        vector<int> ys = {start[1], goal[1]};
        for (auto& road : shortcuts) {
            xs.push_back(road[0]);
            xs.push_back(road[2]);
            ys.push_back(road[1]);
            ys.push_back(road[3]);
        }
        int m = xs.size();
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
            for (int v = 0; v < m; v++) {
                long long walk = best[u] + abs(xs[v] - xs[u]) + abs(ys[v] - ys[u]);
                best[v] = min(best[v], walk);
            }
            if (u >= 2 && u % 2 == 0) {
                best[u + 1] = min(best[u + 1], best[u] + shortcuts[(u - 2) / 2][4]);
            }
        }
        return (int)best[1];
    }
};
