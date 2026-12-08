#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findPoisonedDuration(vector<int>& timeSeries, int duration) {
        // The last strike always lasts its full duration. Each earlier one lasts until the next strike or its duration.
        int total = duration;
        for (size_t i = 0; i + 1 < timeSeries.size(); i++) {
            total += min(duration, timeSeries[i + 1] - timeSeries[i]);
        }
        return total;
    }
};
