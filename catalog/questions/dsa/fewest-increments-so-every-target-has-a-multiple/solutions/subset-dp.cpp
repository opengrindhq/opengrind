#include <algorithm>
#include <climits>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumIncrements(vector<int>& nums, vector<int>& target) {
        int k = target.size();
        int full = (1 << k) - 1;
        const long long INF = LLONG_MAX / 4;
        vector<long long> lcmOf(full + 1, 1);
        for (int group = 1; group <= full; group++) {
            int rest = group & (group - 1);
            int low = __builtin_ctz(group);
            long long a = lcmOf[rest], t = target[low];
            lcmOf[group] = a / gcd(a, t) * t;
        }
        vector<long long> best(full + 1, INF);
        best[0] = 0;
        for (int value : nums) {
            vector<long long> cost(full + 1);
            for (int group = 0; group <= full; group++) {
                cost[group] = (lcmOf[group] - value % lcmOf[group]) % lcmOf[group];
            }
            vector<long long> upcoming = best;
            for (int served = 0; served <= full; served++) {
                if (best[served] == INF) continue;
                int freeBits = full ^ served;
                for (int group = freeBits; group > 0; group = (group - 1) & freeBits) {
                    int covered = served | group;
                    long long total = best[served] + cost[group];
                    long long kept = min(upcoming[covered], total);
                    upcoming[covered] = kept;
                }
            }
            best = upcoming;
        }
        return (int)best[full];
    }
};
