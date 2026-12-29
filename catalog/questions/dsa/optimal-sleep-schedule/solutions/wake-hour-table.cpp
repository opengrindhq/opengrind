#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxGoodWakeups(int hours, int low, int high, vector<int>& sleeps) {
        // best[hour] is the most good wake-ups among the plans so far that end at this hour, or -1 if none does.
        vector<int> best(hours, -1);
        best[0] = 0;
        for (int night = 0; night < (int)sleeps.size(); night++) {
            int full = sleeps[night];
            vector<int> before = best;
            best.assign(hours, -1);
            for (int hour = 0; hour < hours; hour++) {
                if (before[hour] < 0) continue;
                for (int sleep : {full, full - 1}) {
                    int wake = (hour + sleep) % hours;
                    int gain = (wake >= low && wake <= high) ? 1 : 0;
                    int total = before[hour] + gain;
                    int held = best[wake];
                    best[wake] = max(held, total);
                }
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
