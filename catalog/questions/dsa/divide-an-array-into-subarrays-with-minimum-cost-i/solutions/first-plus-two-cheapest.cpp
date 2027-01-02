#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumCost(vector<int>& nums) {
        vector<int> rest(nums.begin() + 1, nums.end());
        sort(rest.begin(), rest.end());
        int total = nums[0] + rest[0] + rest[1];
        return total;
    }
};
