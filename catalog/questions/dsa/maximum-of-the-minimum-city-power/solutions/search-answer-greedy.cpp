#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxPower(vector<int>& stations, int r, int k) {
        int n = stations.size();
        vector<long long> prefix(n + 1, 0);
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stations[i];
        vector<long long> power(n);
        for (int i = 0; i < n; i++) power[i] = prefix[min(n, i + r + 1)] - prefix[max(0, i - r)];

        // Can k stations lift every city to target? Missing stations go as far right as they reach.
        auto enough = [&](long long target) {
            vector<long long> added(n + 1, 0);
            long long extra = 0, used = 0;
            for (int i = 0; i < n; i++) {
                extra += added[i];
                long long now = power[i] + extra;
                long long shortBy = max(0LL, target - now);
                int end = min(n, i + 2 * r + 1);  // the first city the new stations don't reach
                extra += shortBy;
                added[end] -= shortBy;
                used += shortBy;
                if (used > k) return false;
            }
            return true;
        };

        long long lo = *min_element(power.begin(), power.end());
        long long hi = lo + k;
        while (lo < hi) {
            long long mid = (lo + hi + 1) / 2;
            bool fits = enough(mid);
            if (fits) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
};
