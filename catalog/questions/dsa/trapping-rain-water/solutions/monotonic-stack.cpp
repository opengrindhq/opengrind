#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int trap(vector<int>& height) {
        int total = 0;
        vector<int> stack;  // indices; their heights never increase from bottom to top
        for (int i = 0; i < (int)height.size(); i++) {
            int h = height[i];
            while (!stack.empty() && height[stack.back()] < h) {
                int floor = stack.back();
                stack.pop_back();
                if (stack.empty()) {
                    break;  // no wall on the left: this layer runs off the left end
                }
                int left = stack.back();
                int level = min(height[left], h);
                int width = i - left - 1;
                int base = height[floor];
                int depth = level - base;
                int water = width * depth;
                total += water;
            }
            stack.push_back(i);
        }
        return total;
    }
};
