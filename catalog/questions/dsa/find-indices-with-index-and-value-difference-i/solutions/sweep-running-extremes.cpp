#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findIndices(vector<int>& nums, int indexDifference, int valueDifference) {
        int low = -1, high = -1;
        int n = nums.size();
        for (int j = indexDifference; j < n; j++) {
            int i = j - indexDifference;
            if (low == -1 || nums[i] < nums[low]) low = i;
            if (high == -1 || nums[i] > nums[high]) high = i;
            if (nums[j] - nums[low] >= valueDifference) return {low, j};
            if (nums[high] - nums[j] >= valueDifference) return {high, j};
        }
        return {-1, -1};
    }
};
