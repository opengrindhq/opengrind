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
                high = mid;  // every faster speed is on time too; mid may still be the smallest
            } else {
                low = mid + 1;  // mid is late, so every slower speed is too
            }
        }
        return low;
    }

private:
    // Every ride but the last is rounded up: the next one leaves at a whole hour.
    bool onTime(const vector<int>& dist, long long hundredths, int speed) {
        long long wholeHours = 0;
        for (size_t i = 0; i + 1 < dist.size(); i++) {
            wholeHours += (dist[i] + speed - 1) / speed;
        }
        // wholeHours + last ride / speed <= hour, multiplied through so that nothing is rounded.
        return 100 * (wholeHours * speed + dist.back()) <= hundredths * speed;
    }
};
