#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findIndices(vector<int>& nums, int indexDifference, int valueDifference) {
        int low = -1, high = -1;  // positions of the smallest and largest value among the allowed earlier positions
        for (int j = indexDifference; j < (int)nums.size(); j++) {
            int i = j - indexDifference;
            if (low < 0 || nums[i] < nums[low]) low = i;
            if (high < 0 || nums[i] > nums[high]) high = i;
            if (abs(nums[j] - nums[low]) >= valueDifference) return {low, j};
            if (abs(nums[j] - nums[high]) >= valueDifference) return {high, j};
        }
        return {-1, -1};
    }
};
