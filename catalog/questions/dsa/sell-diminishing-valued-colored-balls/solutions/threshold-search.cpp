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

        // Balls priced above t: every ball of the colours with more than t, minus the t cheapest of each.
        auto ballsAbove = [&](long long t) {
            int i = upper_bound(values.begin(), values.end(), t) - values.begin();
            long long whole = suffix[i];
            long long cheap = t * (m - i);
            long long over = whole - cheap;
            return over;
        };

        long long lo = 0, hi = values.back();
        while (lo < hi) {
            long long mid = (lo + hi) / 2;
            long long above = ballsAbove(mid);
            if (above <= orders) hi = mid;
            else lo = mid + 1;
        }
        long long threshold = lo;

        long long total = 0, sold = 0;
        for (long long v : values) {
            if (v > threshold) {
                long long first = threshold + 1;  // this colour sells the prices first through v
                long long count = v - threshold;
                long long series = (first + v) * count / 2;
                total += series;
                sold += count;
            }
        }
        long long rest = orders - sold;
        total += rest * threshold;  // the rest sell at the threshold price
        return (int)(total % 1000000007LL);
    }
};
