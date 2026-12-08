#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int kCenters(vector<vector<int>>& dist, int k) {
        int n = dist.size();
        int best = INT_MAX;
        for (int mask = 1; mask < (1 << n); mask++) {
            if (__builtin_popcount(mask) != k) continue;
            int worst = 0;
            for (int city = 0; city < n; city++) {
                int nearest = INT_MAX;
                for (int s = 0; s < n; s++) {
                    if (mask >> s & 1) nearest = min(nearest, dist[city][s]);
                }
                worst = max(worst, nearest);
            }
            best = min(best, worst);
        }
        return best;
    }
};
