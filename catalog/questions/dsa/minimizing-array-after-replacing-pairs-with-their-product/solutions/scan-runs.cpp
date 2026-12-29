#include <vector>
using namespace std;

class Solution {
public:
    int minArrayLength(vector<int>& nums, int k) {
        // Zero times anything is zero, so a zero can take in the whole array.
        for (int x : nums) {
            if (x == 0) return 1;
        }
        int groups = 1;
        int start = 0;  // where the current group begins
        long long product = nums[0];
        for (int i = 1; i < (int)nums.size(); i++) {
            long long joined = product * nums[i];
            if (joined <= k) {
                product = joined;
            } else {
                groups++;
                start = i;
                product = nums[i];
            }
        }
        return groups;
    }
};
