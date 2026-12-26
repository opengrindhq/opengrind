#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSubsetDifference(vector<int>& arr) {
        int total = 0;
        for (int x : arr) total += x;
        vector<bool> can(total + 1, false);  // can[s]: some group of the elements so far adds up to exactly s
        can[0] = true;
        for (int x : arr) {
            for (int s = total; s >= x; s--) {  // downward, so an element never builds on itself
                int rest = s - x;
                if (can[rest]) can[s] = true;
            }
        }
        int best = total;
        for (int lighter = 0; lighter <= total / 2; lighter++) {  // the smaller sum is never above half the total
            if (can[lighter]) {
                int other = total - lighter;
                int gap = other - lighter;
                best = min(best, gap);
            }
        }
        return best;
    }
};
