#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findPivot(vector<int>& nums) {
        int n = nums.size();
        // Smallest value at or after each index. The extra slot at n stands for an empty right side.
        vector<int> suffixMin(n + 1, INT_MAX);
        for (int i = n - 1; i >= 0; i--) {
            suffixMin[i] = min(nums[i], suffixMin[i + 1]);
        }
        int leftMax = -1; // an empty left side passes, since every value is at least 0
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int rightMin = suffixMin[i + 1];
            if (leftMax < x && x < rightMin) {
                return x;
            }
            leftMax = max(leftMax, x);
        }
        return -1;
    }
};
