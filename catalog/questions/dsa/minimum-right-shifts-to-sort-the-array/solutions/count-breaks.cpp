#include <vector>
using namespace std;

class Solution {
public:
    int minimumRightShifts(vector<int>& nums) {
        int n = nums.size();
        // Positions where a value is bigger than the one after it, wrapping from the last value to the first.
        vector<int> breaks;
        for (int i = 0; i < n; i++) {
            if (nums[i] > nums[(i + 1) % n]) breaks.push_back(i);
        }
        if (breaks.empty()) return 0;
        if (breaks.size() > 1) return -1;
        // The smallest value sits right after the single break and must travel to index 0.
        return n - 1 - breaks[0];
    }
};
