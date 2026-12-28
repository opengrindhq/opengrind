#include <vector>
using namespace std;

class Solution {
public:
    long long sumOfMaximums(vector<int>& nums) {
        int n = nums.size();
        // left[i]: how many starts nums[i] can use, back to the nearest value at least as large.
        // right[i]: how many ends it can use, on to the nearest strictly larger value.
        // The tie rule gives each piece exactly one owner: its leftmost largest value.
        vector<int> left(n), right(n), stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && nums[stack.back()] < nums[i]) stack.pop_back();
            int before = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
            int starts = i - before;
            left[i] = starts;
        }
        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!stack.empty() && nums[stack.back()] <= nums[i]) stack.pop_back();
            int after = stack.empty() ? n : stack.back();
            stack.push_back(i);
            int ends = after - i;
            right[i] = ends;
        }
        long long total = 0;
        for (int k = 0; k < n; k++) {
            long long pieces = (long long)left[k] * right[k];  // any of its starts with any of its ends
            long long added = nums[k] * pieces;
            total += added;
        }
        return total;
    }
};
