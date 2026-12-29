#include <algorithm>
#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    long long minNumberOfSeconds(int mountainHeight, vector<int>& workerTimes) {
        // The fastest worker clearing the whole mountain alone is always enough.
        long long low = 0;
        long long high = (long long)*min_element(workerTimes.begin(), workerTimes.end()) * mountainHeight * (mountainHeight + 1) / 2;
        while (low < high) {
            long long mid = low + (high - low) / 2;
            long long cleared = metresCleared(mid, mountainHeight, workerTimes);
            if (cleared >= mountainHeight) {
                high = mid;  // mid is enough, so every later second is too; mid may still be the least
            } else {
                low = mid + 1;  // mid is too early, so every earlier second is too
            }
        }
        return low;
    }

private:
    // The metres the crew clears by then. Stops early once they cover the mountain.
    long long metresCleared(long long seconds, int mountainHeight, const vector<int>& workerTimes) {
        long long total = 0;
        for (int time : workerTimes) {
            total += mostMetres(seconds, time, mountainHeight);
            if (total >= mountainHeight) {
                break;
            }
        }
        return total;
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
