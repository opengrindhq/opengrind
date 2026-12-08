#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistinctPairSum(vector<int>& nums) {
        int first = max(nums[0], nums[1]);
        int second = min(nums[0], nums[1]);
        for (size_t i = 2; i < nums.size(); i++) {
            int x = nums[i];
            if (x > first) {
                second = first;
                first = x;
            } else if (x > second) {
                second = x;
            }
        }
        return first + second;
    }
};
