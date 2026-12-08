#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSubArray(vector<int>& nums) {
        int best = nums[0];
        int current = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            // A run that ends here either extends the best run before it or starts fresh at this number.
            current = max(nums[i], current + nums[i]);
            best = max(best, current);
        }
        return best;
    }
};
