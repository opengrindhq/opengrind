#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpeedOnTime(vector<int>& dist, double hour) {
        // The hour has at most two decimals, so this is exact.
        long long hundredths = llround(hour * 100);
        int low = 1, high = 10000000;
        if (!onTime(dist, hundredths, high)) return -1;
        while (low < high) {
            int mid = low + (high - low) / 2;
            if (onTime(dist, hundredths, mid)) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }

private:
    // Every ride but the last ends on a whole hour before the next one leaves.
    bool onTime(const vector<int>& dist, long long hundredths, int speed) {
        long long wholeHours = 0;
        for (size_t i = 0; i + 1 < dist.size(); i++) {
            wholeHours += (dist[i] + speed - 1) / speed;
        }
        return 100 * (wholeHours * speed + dist.back()) <= hundredths * speed;
    }
};
