#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumTotalDistance(vector<int>& robot, vector<vector<int>>& factory) {
        sort(robot.begin(), robot.end());
        sort(factory.begin(), factory.end());
        int n = robot.size();
        const long long INF = 1000000000000000000LL;
        vector<long long> best(n + 1, INF);
        best[0] = 0;
        for (const vector<int>& site : factory) {
            long long pos = site[0];
            int limit = site[1];
            vector<long long> nxt = best;
            for (int i = 1; i <= n; i++) {
                long long cost = 0;
                for (int k = 1; k <= min(limit, i); k++) {
                    long long d = robot[i - k] - pos;
                    cost += d < 0 ? -d : d;
                    if (best[i - k] < INF) nxt[i] = min(nxt[i], best[i - k] + cost);
                }
            }
            best = nxt;
        }
        return best[n];
    }
};
