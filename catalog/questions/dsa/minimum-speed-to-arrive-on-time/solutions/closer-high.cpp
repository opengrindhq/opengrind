#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpeedOnTime(vector<int>& dist, double hour) {
        // The hour has at most two decimals, so this is exact.
        long long hundredths = llround(hour * 100);
        long long last = dist.back();
        // Every ride but the last uses at least one whole hour. This is the most the last ride can have.
        long long left = hundredths - 100 * ((long long)dist.size() - 1);
        if (left <= 0) return -1;
        // At this speed the rides before the last take one hour each, and the last fits in what is left.
        long long longest = *max_element(dist.begin(), dist.end());
        long long low = 1, high = max(longest, (100 * last + left - 1) / left);
        while (low < high) {
            long long mid = low + (high - low) / 2;
            // Every ride but the last is rounded up: the next one leaves at a whole hour.
            long long wholeHours = 0;
            for (size_t i = 0; i + 1 < dist.size(); i++) {
                wholeHours += (dist[i] + mid - 1) / mid;
            }
            // wholeHours + last / mid <= hour, multiplied through so that nothing is rounded.
            if (100 * (wholeHours * mid + last) <= hundredths * mid) {
                high = mid;  // every faster speed is on time too; mid may still be the smallest
            } else {
                low = mid + 1;  // mid is late, so every slower speed is too
            }
        }
        return (int)low;
    }
};
