#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findPivotElement(vector<int>& nums) {
        int n = nums.size();
        // suffixMin[j] is the smallest value from index j to the end. The extra slot stands for "nothing after".
        vector<int> suffixMin(n + 1, INT_MAX);
        for (int j = n - 1; j >= 0; j--) {
            int nextMin = suffixMin[j + 1];  // smallest value after index j
            suffixMin[j] = min(nums[j], nextMin);
        }
        int leftMax = INT_MIN;  // biggest value before index i
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            int rightMin = suffixMin[i + 1];  // smallest value after index i
            if (leftMax < x && x < rightMin) return i;
            leftMax = max(leftMax, x);
        }
        return -1;
    }
};
