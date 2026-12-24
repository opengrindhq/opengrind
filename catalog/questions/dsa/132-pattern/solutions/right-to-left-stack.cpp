#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    bool find132pattern(vector<int>& nums) {
        int middle = INT_MIN;  // the largest value popped so far; a bigger one stands on its left
        vector<int> stack;  // values with no bigger one on their left yet, smallest on top
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            int value = nums[i];
            if (value < middle) {
                return true;
            }
            while (!stack.empty() && stack.back() < value) {
                middle = stack.back();
                stack.pop_back();
            }
            stack.push_back(value);
        }
        return false;
    }
};
