#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minClosedWalk(int n, vector<vector<int>>& roads) {
        const long long INF = (long long)1e18;
        vector<vector<long long>> dist(n, vector<long long>(n, INF));
        for (int i = 0; i < n; i++) dist[i][i] = 0;
        vector<int> count(n, 0);  // roads at each city
        long long total = 0;
        for (auto& road : roads) {
            int a = road[0] - 1, b = road[1] - 1;
            long long t = road[2];
            dist[a][b] = dist[b][a] = min(dist[a][b], t);
            count[a]++;
            count[b]++;
            total += t;
        }

        // Cheapest routes: let each city take a turn as a stop on the way.
        for (int mid = 0; mid < n; mid++)
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    dist[i][j] = min(dist[i][j], dist[i][mid] + dist[mid][j]);
        for (int i = 0; i < n; i++)
            if (dist[0][i] >= INF) return -1;

        vector<int> odd;
        for (int i = 0; i < n; i++)
            if (count[i] % 2 == 1) odd.push_back(i);
        int k = odd.size();
        // best[group] is the least extra time that pairs up the odd cities whose bits are set in group.
        vector<long long> best(1 << k, INF);
        best[0] = 0;
        for (int group = 1; group < (1 << k); group++) {
            if (__builtin_popcount(group) % 2 == 1) continue;
            int p = __builtin_ctz(group);  // the lowest city in the group
            int first = odd[p];
            for (int q = p + 1; q < k; q++) {
                if ((group >> q) & 1) {
                    int partner = odd[q];
                    int others = group ^ (1 << p) ^ (1 << q);
                    long long cost = dist[first][partner] + best[others];
                    best[group] = min(best[group], cost);
                }
            }
        }
        long long extra = best[(1 << k) - 1];
        return (int)(total + extra);
    }
};
