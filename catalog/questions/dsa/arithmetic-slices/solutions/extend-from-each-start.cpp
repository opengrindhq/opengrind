#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArithmeticSlices(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        for (int start = 0; start < n - 2; start++) {
            int gap = nums[start + 1] - nums[start];
            int found = 0;
            int end = start + 2;
            while (end < n && nums[end] - nums[end - 1] == gap) {
                found++;  // nums[start..end] keeps the gap all the way
                end++;
            }
            count += found;
        }
        return count;
    }
};
