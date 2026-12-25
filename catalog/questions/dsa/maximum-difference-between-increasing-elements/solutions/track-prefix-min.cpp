#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int maximumDifference(vector<int>& nums) {
        int min_val = nums[0];
        int best = -1;
        for (size_t j = 1; j < nums.size(); j++) {
            if (nums[j] > min_val) {
                int difference = nums[j] - min_val;  // the best pair that ends at j
                best = max(best, difference);
            } else {
                min_val = nums[j];
            }
        }
        return best;
    }
};
