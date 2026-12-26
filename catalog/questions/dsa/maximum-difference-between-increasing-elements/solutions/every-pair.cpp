#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumDifference(vector<int>& nums) {
        int best = -1;
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int difference = nums[j] - nums[i];
                if (difference > 0) {  // nums[i] < nums[j]
                    best = max(best, difference);
                }
            }
        }
        return best;
    }
};
