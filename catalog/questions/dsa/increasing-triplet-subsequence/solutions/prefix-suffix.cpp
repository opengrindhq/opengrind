#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool increasingTriplet(vector<int>& nums) {
        int n = nums.size();
        vector<int> smallestBefore(n);
        int low = nums[0];
        for (int j = 0; j < n; j++) {
            smallestBefore[j] = low;
            low = min(low, nums[j]);
        }
        int largestAfter = nums[n - 1];
        for (int j = n - 1; j >= 0; j--) {
            if (smallestBefore[j] < nums[j] && nums[j] < largestAfter) return true;
            largestAfter = max(largestAfter, nums[j]);
        }
        return false;
    }
};
