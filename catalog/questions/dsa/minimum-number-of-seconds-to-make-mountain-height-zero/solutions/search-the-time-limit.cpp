#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    long long minNumberOfSeconds(int mountainHeight, vector<int>& workerTimes) {
        long long low = 0;
        long long high = (long long)*min_element(workerTimes.begin(), workerTimes.end()) * mountainHeight * (mountainHeight + 1) / 2;
        while (low < high) {
            long long mid = low + (high - low) / 2;
            if (canFinish(mid, mountainHeight, workerTimes)) {
                high = mid;
            } else {
                low = mid + 1;
            }
        }
        return low;
    }

private:
    bool canFinish(long long seconds, int mountainHeight, const vector<int>& workerTimes) {
        long long cleared = 0;
        for (int time : workerTimes) {
            cleared += mostMetres(seconds, time, mountainHeight);
            if (cleared >= mountainHeight) {
                return true;
            }
        }
        return false;
    }

    // The largest block x with time * (1 + 2 + ... + x) <= seconds, capped at the mountain height.
    long long mostMetres(long long seconds, int time, int mountainHeight) {
        long long budget = seconds / time;
        if (budget >= (long long)mountainHeight * (mountainHeight + 1) / 2) {
            return mountainHeight;
        }
        long long x = (long long)((sqrt((double)(8 * budget + 1)) - 1) / 2);
        while (x * (x + 1) / 2 > budget) {
            x--;
        }
        while ((x + 1) * (x + 2) / 2 <= budget) {
            x++;
        }
        return x;
    }
};
