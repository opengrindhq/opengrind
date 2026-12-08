#include <vector>
using namespace std;

class Solution {
public:
    int findMinimum(vector<int>& nums) {
        int low = nums[0];
        for (int i = 1; i < (int)nums.size(); i++) {
            if (nums[i] < low) {
                low = nums[i];
            }
        }
        return low;
    }
};
