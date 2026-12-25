#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpeedOnTime(vector<int>& dist, double hour) {
        // The hour has at most two decimals, so this is exact.
        long long hundredths = llround(hour * 100);
        for (int speed = 1; speed <= 10000000; speed++) {
            // Every ride but the last is rounded up: the next one leaves at a whole hour.
            long long wholeHours = 0;
            for (size_t i = 0; i + 1 < dist.size(); i++) {
                wholeHours += (dist[i] + speed - 1) / speed;
            }
            // wholeHours + dist.back() / speed <= hour, multiplied through so that nothing is rounded.
            if (100 * (wholeHours * speed + dist.back()) <= hundredths * speed) return speed;
        }
        return -1;
    }
};
