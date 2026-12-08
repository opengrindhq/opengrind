#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumTop(vector<int>& nums, int k) {
        int n = nums.size();
        if (k == 0) {
            return nums[0];
        }
        if (n == 1) {
            return k % 2 == 1 ? -1 : nums[0];
        }
        if (k > n) {
            return *max_element(nums.begin(), nums.end());
        }
        int best = -1;
        for (int i = 0; i < k - 1; i++) {
            best = max(best, nums[i]);
        }
        if (k < n) {
            best = max(best, nums[k]);
        }
        return best;
    }
};
