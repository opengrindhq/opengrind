#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxProfit(vector<int>& inventory, int orders) {
        vector<long long> values(inventory.begin(), inventory.end());
        sort(values.begin(), values.end());
        int m = values.size();
        vector<long long> suffix(m + 1, 0);  // suffix[i] is the sum of values[i:]
        for (int i = m - 1; i >= 0; i--) suffix[i] = suffix[i + 1] + values[i];

        auto ballsAbove = [&](long long t) {
            int i = upper_bound(values.begin(), values.end(), t) - values.begin();
            return suffix[i] - t * (m - i);
        };

        long long lo = 0, hi = values.back();
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            if (ballsAbove(mid) <= orders) hi = mid;
            else lo = mid + 1;
        }
        long long threshold = lo;

        long long total = 0, sold = 0;
        for (long long v : values) {
            if (v > threshold) {
                long long count = v - threshold;
                total += (v + threshold + 1) * count / 2;
                sold += count;
            }
        }
        total += (orders - sold) * threshold;
        return (int)(total % 1000000007LL);
    }
};
