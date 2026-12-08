#include <vector>
using namespace std;

class Solution {
public:
    int minArrayLength(vector<int>& nums, int k) {
        for (int x : nums) {
            if (x == 0) return 1;
        }
        int groups = 1;
        long long product = nums[0];
        for (size_t i = 1; i < nums.size(); i++) {
            if (product * nums[i] <= k) {
                product *= nums[i];
            } else {
                groups++;
                product = nums[i];
            }
        }
        return groups;
    }
};
