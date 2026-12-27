#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxResources(vector<int>& starts, vector<int>& ends, vector<int>& counts) {
        int best = 0;
        // The total only rises when an interval starts, so the start moments are enough.
        for (int t : starts) {
            int total = 0;
            for (size_t i = 0; i < starts.size(); i++) {
                if (starts[i] <= t && t < ends[i]) {  // running at t; one that stops at t is already gone
                    total += counts[i];
                }
            }
            best = max(best, total);
        }
        return best;
    }
};
