#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int trap(vector<int>& height) {
        int left = 0, right = (int)height.size() - 1;
        int leftMax = 0, rightMax = 0;
        int total = 0;
        while (left < right) {
            // The shorter side's level is settled: the column under the other
            // pointer is at least as tall as everything seen from this side.
            if (height[left] < height[right]) {
                int h = height[left];
                leftMax = max(leftMax, h);
                int water = leftMax - h;
                total += water;
                left++;
            } else {
                int h = height[right];
                rightMax = max(rightMax, h);
                int water = rightMax - h;
                total += water;
                right--;
            }
        }
        return total;
    }
};
