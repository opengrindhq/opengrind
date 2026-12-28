#include <vector>
using namespace std;

class Solution {
public:
    int validSubarraySize(vector<int>& nums, int threshold) {
        int n = nums.size();
        // left[i]: nearest position to the left holding a smaller value, or -1.
        // right[i]: nearest position to the right holding a value no larger than nums[i], or n.
        vector<int> left(n, -1), right(n, n);
        vector<int> stack;  // positions still waiting for their right stop
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && nums[stack.back()] >= nums[i]) {
                int done = stack.back();
                stack.pop_back();
                right[done] = i;
            }
            int below = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
            left[i] = below;
        }
        // Between its two stops every value is at least nums[low], so nums[low] is the smallest value there.
        for (int low = 0; low < n; low++) {
            int start = left[low] + 1;
            int end = right[low] - 1;
            int size = end - start + 1;
            long long product = (long long)nums[low] * size;
            if (product > threshold) return size;
        }
        return -1;
    }
};
