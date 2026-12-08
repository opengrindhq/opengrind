#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int totalSteps(vector<int>& nums) {
        int n = nums.size();
        vector<int> removedIn(n, 0);  // the step in which nums[i] is removed; 0 if it never is
        vector<int> stack;            // indices whose removal is still open, to be settled by later values
        for (int i = 0; i < n; i++) {
            int wait = 0;
            while (!stack.empty() && nums[stack.back()] <= nums[i]) {
                wait = max(wait, removedIn[stack.back()]);
                stack.pop_back();
            }
            if (!stack.empty()) removedIn[i] = wait + 1;
            stack.push_back(i);
        }
        return *max_element(removedIn.begin(), removedIn.end());
    }
};
