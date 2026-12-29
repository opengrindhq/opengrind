#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxPower(vector<int>& stations, int r, int k) {
        int n = stations.size();
        vector<long long> power(n, 0);
        for (int i = 0; i < n; i++) {
            for (int j = max(0, i - r); j <= min(n - 1, i + r); j++) power[i] += stations[j];
        }

        // Walk left to right. A short city gets its missing stations as far right as their range
        // reaches, so they also help the cities after it.
        auto stationsNeeded = [&](long long target) {
            vector<long long> now = power;
            vector<long long> built(n, 0);
            for (int i = 0; i < n; i++) {
                long long shortBy = target - now[i];
                if (shortBy > 0) {
                    int build = min(n - 1, i + r);
                    built[build] += shortBy;
                    int first = build - r, last = min(n - 1, build + r);
                    for (int j = first; j <= last; j++) now[j] += shortBy;
                }
            }
            long long total = 0;
            for (long long count : built) total += count;
            return total;
        };

        long long best = *min_element(power.begin(), power.end());
        while (true) {
            long long target = best + 1;
            long long needed = stationsNeeded(target);
            if (needed > k) return best;  // a higher target never needs fewer stations
            best = target;
        }
    }
};
