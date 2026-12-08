#include <vector>
using namespace std;

class Solution {
public:
    vector<int> largestSubarray(vector<int>& nums, int k) {
        int n = nums.size();
        int best = 0;
        for (int i = 1; i <= n - k; i++) {
            if (nums[i] > nums[best]) best = i;
        }
        return vector<int>(nums.begin() + best, nums.begin() + best + k);
    }
};
