#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findPivot(vector<int>& nums) {
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int leftMax = -1;  // an empty left side passes, since every value is at least 0
            for (int j = 0; j < i; j++) {
                leftMax = max(leftMax, nums[j]);
            }
            int rightMin = INT_MAX;  // an empty right side passes
            for (int j = i + 1; j < n; j++) {
                rightMin = min(rightMin, nums[j]);
            }
            if (leftMax < x && x < rightMin) {
                return x;
            }
        }
        return -1;
    }
};
