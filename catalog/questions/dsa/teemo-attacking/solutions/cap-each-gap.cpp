#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int findPoisonedDuration(vector<int>& timeSeries, int duration) {
        // No later strike resets the last one, so it always counts in full.
        int total = duration;
        for (size_t i = 0; i + 1 < timeSeries.size(); i++) {
            int strike = timeSeries[i], nextStrike = timeSeries[i + 1];
            int gap = nextStrike - strike;
            // The poison ends when it runs out or when the next strike resets it, whichever comes first.
            int added = min(duration, gap);
            total += added;
        }
        return total;
    }
};
