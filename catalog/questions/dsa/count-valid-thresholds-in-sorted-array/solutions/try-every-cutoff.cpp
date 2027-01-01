#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countValidThresholds(vector<int>& complexities, int a, int b) {
        int highest = *max_element(complexities.begin(), complexities.end());
        int count = 0;
        // Below 1 nothing is below the cutoff, and past the highest value nothing is at or above it.
        for (int cutoff = 1; cutoff <= highest; cutoff++) {
            int below = 0;
            for (int value : complexities) {
                if (value < cutoff) below++;
            }
            int rest = (int)complexities.size() - below;
            if (below == b && rest == a) count++;
        }
        return count;
    }
};
