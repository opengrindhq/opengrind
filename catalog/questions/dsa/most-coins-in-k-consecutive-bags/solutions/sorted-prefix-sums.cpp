#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumCoins(vector<vector<int>>& coins, int k) {
        vector<vector<long long>> segs;
        for (auto& c : coins) segs.push_back({c[0], c[1], c[2]});
        sort(segs.begin(), segs.end());
        int n = segs.size();
        vector<long long> full(n + 1, 0);
        for (int i = 0; i < n; i++)
            full[i + 1] = full[i] + segs[i][2] * (segs[i][1] - segs[i][0] + 1);

        auto upTo = [&](long long x) -> long long {
            int lo = 0, hi = n - 1, j = -1;
            while (lo <= hi) {
                int mid = (lo + hi) / 2;
                if (segs[mid][0] <= x) {
                    j = mid;
                    lo = mid + 1;
                } else {
                    hi = mid - 1;
                }
            }
            if (j < 0) return 0;
            return full[j] + segs[j][2] * (min(x, segs[j][1]) - segs[j][0] + 1);
        };

        vector<long long> starts = {1};
        for (auto& s : segs) {
            starts.push_back(s[0]);
            starts.push_back(max(1LL, s[1] + 1 - k));
        }
        long long best = 0;
        for (long long s : starts) best = max(best, upTo(s + k - 1) - upTo(s - 1));
        return best;
    }
};
