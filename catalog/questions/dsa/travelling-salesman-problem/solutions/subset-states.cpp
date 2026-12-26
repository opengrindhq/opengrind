#include <vector>
using namespace std;

class Solution {
public:
    long long minTour(vector<vector<int>>& dist) {
        int n = dist.size();
        int full = (1 << n) - 1;
        const long long INF = 1LL << 60;
        vector<vector<long long>> best(1 << n, vector<long long>(n, INF));
        best[1][0] = 0;
        for (int mask = 1; mask <= full; mask += 2) {
            for (int last = 0; last < n; last++) {
                long long cost = best[mask][last];
                if (cost == INF || !((mask >> last) & 1)) continue;
                for (int nxt = 0; nxt < n; nxt++) {
                    if ((mask >> nxt) & 1) continue;
                    int nmask = mask | (1 << nxt);
                    long long cand = cost + dist[last][nxt];
                    if (cand < best[nmask][nxt]) best[nmask][nxt] = cand;
                }
            }
        }
        long long answer = INF;
        for (int last = 1; last < n; last++) {
            long long home = dist[last][0];
            long long tour = best[full][last] + home;
            if (tour < answer) answer = tour;
        }
        return answer;
    }
};
