#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int ops = 0;
        int prev = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            if (nums[i] <= prev) {
                ops += prev + 1 - nums[i];
                prev = prev + 1;
            } else {
                prev = nums[i];
            }
        }
        return ops;
    }
};
