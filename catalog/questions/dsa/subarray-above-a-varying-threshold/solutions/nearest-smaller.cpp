#include <vector>
using namespace std;

class Solution {
public:
    int validSubarraySize(vector<int>& nums, int threshold) {
        int n = nums.size();
        // left[i]: nearest position to the left holding a smaller value, or -1.
        // right[i]: nearest position to the right holding a value no larger than nums[i], or n.
        vector<int> left(n, -1), right(n, n), stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && nums[stack.back()] >= nums[i]) {
                right[stack.back()] = i;
                stack.pop_back();
            }
            left[i] = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
        }
        for (int i = 0; i < n; i++) {
            long long size = right[i] - left[i] - 1;
            if ((long long)nums[i] * size > threshold) return (int)size;
        }
        return -1;
    }
};
