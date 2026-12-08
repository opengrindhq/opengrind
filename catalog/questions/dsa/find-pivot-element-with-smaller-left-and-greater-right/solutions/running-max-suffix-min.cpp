#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int findPivot(vector<int>& nums) {
        int n = nums.size();
        vector<int> suffixMin(n + 1, INT_MAX);
        for (int i = n - 1; i >= 0; i--) {
            suffixMin[i] = min(nums[i], suffixMin[i + 1]);
        }
        int leftMax = -1;
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            if (leftMax < x && x < suffixMin[i + 1]) {
                return x;
            }
            leftMax = max(leftMax, x);
        }
        return -1;
    }
};
