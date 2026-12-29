#include <vector>
using namespace std;

class Solution {
public:
    bool hasZeroSumSubarray(vector<int>& nums) {
        int n = nums.size();
        for (int start = 0; start < n; start++) {
            long long total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the sum of the block from start to end
                if (total == 0) return true;
            }
        }
        return false;
    }
};
