#include <vector>
using namespace std;

class Solution {
public:
    int countBowlSubarrays(vector<int>& nums) {
        int n = nums.size();
        vector<int> prevTaller(n, -1), nextTaller(n, n), stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && nums[stack.back()] < nums[i]) {
                nextTaller[stack.back()] = i;
                stack.pop_back();
            }
            prevTaller[i] = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
        }
        int count = 0;
        for (int m = 0; m < n; m++) {
            if (prevTaller[m] >= 0 && nextTaller[m] < n) count++;
        }
        return count;
    }
};
