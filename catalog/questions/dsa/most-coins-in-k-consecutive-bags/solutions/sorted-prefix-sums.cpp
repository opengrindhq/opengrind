#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumCoins(vector<vector<int>>& coins, int k) {
        vector<vector<int>> stretches = coins;
        sort(stretches.begin(), stretches.end());
        int n = stretches.size();
        vector<long long> full = {0};  // full[j]: all the coins in the first j stretches
        vector<long long> lefts = {1};
        for (auto& stretch : stretches) {
            long long start = stretch[0], end = stretch[1], count = stretch[2];
            long long held = count * (end - start + 1);
            full.push_back(full.back() + held);
            long long ending = max(1LL, end - k + 1);
            lefts.push_back(start);
            lefts.push_back(ending);
        }

        auto coinsUpTo = [&](long long bag) -> long long {
            int lo = 0, hi = n - 1, j = -1;  // j: the last stretch that starts by this bag
            while (lo <= hi) {
                int mid = (lo + hi) / 2;
                if (stretches[mid][0] <= bag) {
                    j = mid;
                    lo = mid + 1;
                } else {
                    hi = mid - 1;
                }
            }
            if (j < 0) return 0;
            long long first = stretches[j][0], last = stretches[j][1], each = stretches[j][2];
            return full[j] + each * (min(bag, last) - first + 1);
        };

        long long best = 0;
        for (long long left : lefts) {
            long long right = left + k - 1;
            long long through = coinsUpTo(right);
            long long before = coinsUpTo(left - 1);
            long long total = through - before;
            best = max(best, total);
        }
        return best;
    }
};
