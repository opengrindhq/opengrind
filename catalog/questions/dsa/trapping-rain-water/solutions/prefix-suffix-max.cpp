#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int trap(vector<int>& height) {
        int n = (int)height.size();
        vector<int> leftMax(n);   // tallest column in height[0..i]
        vector<int> rightMax(n);  // tallest column in height[i..n-1]
        leftMax[0] = height[0];
        for (int i = 1; i < n; i++) {
            leftMax[i] = max(leftMax[i - 1], height[i]);
        }
        rightMax[n - 1] = height[n - 1];
        for (int i = n - 2; i >= 0; i--) {
            rightMax[i] = max(rightMax[i + 1], height[i]);
        }
        int total = 0;
        for (int i = 0; i < n; i++) {
            int level = min(leftMax[i], rightMax[i]);
            int water = level - height[i];
            total += water;
        }
        return total;
    }
};
