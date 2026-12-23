#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int trap(vector<int>& height) {
        int n = (int)height.size();
        int total = 0;
        for (int i = 0; i < n; i++) {
            // Both scans include column i itself, so the level is never below height[i]
            // and no clamping at zero is needed.
            int leftMax = 0;
            for (int j = 0; j <= i; j++) {
                leftMax = max(leftMax, height[j]);
            }
            int rightMax = 0;
            for (int j = i; j < n; j++) {
                rightMax = max(rightMax, height[j]);
            }
            int level = min(leftMax, rightMax);
            int water = level - height[i];
            total += water;
        }
        return total;
    }
};
