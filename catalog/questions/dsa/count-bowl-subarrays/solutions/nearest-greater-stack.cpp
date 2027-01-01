#include <vector>
using namespace std;

class Solution {
public:
    int countBowlSubarrays(vector<int>& nums) {
        int n = nums.size();
        vector<int> prevTaller(n, -1);  // -1: no taller wall on the left
        vector<int> nextTaller(n, n);   // n: no taller wall on the right
        findNearestTaller(nums, prevTaller, nextTaller);
        int count = 0;
        for (int m = 0; m < n; m++) {
            int before = prevTaller[m], after = nextTaller[m];
            if (before >= 0 && after < n) count++;
        }
        return count;
    }

private:
    void findNearestTaller(const vector<int>& nums, vector<int>& left, vector<int>& right) {
        vector<int> stack;  // walls still waiting for a taller wall on their right; the shortest is on top
        for (int i = 0; i < (int)nums.size(); i++) {
            while (!stack.empty() && nums[stack.back()] < nums[i]) {
                int wall = stack.back();
                stack.pop_back();
                right[wall] = i;
            }
            int before = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
            left[i] = before;
        }
    }
};
