#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxWidthRamp(vector<int>& nums) {
        vector<int> starts;
        int n = nums.size();
        for (int p = 0; p < n; p++) {
            // A position is a useful start only if it is lower than everything before it.
            if (starts.empty() || nums[p] < nums[starts.back()]) {
                starts.push_back(p);
            }
        }
        int best = 0;
        for (int q = n - 1; q >= 0; q--) {
            while (!starts.empty() && nums[starts.back()] <= nums[q]) {
                int start = starts.back();  // every later q is closer to it, so it is done
                starts.pop_back();
                int spread = q - start;
                best = max(best, spread);
            }
        }
        return best;
    }
};
