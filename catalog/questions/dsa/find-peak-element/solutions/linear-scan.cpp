#include <vector>
using namespace std;

class Solution {
public:
    int findPeakElement(vector<int>& nums) {
        int n = (int)nums.size();
        for (int i = 0; i < n - 1; i++) {
            int value = nums[i], after = nums[i + 1];
            if (value > after) return i;  // the walk climbed to here, so the value before is smaller too
        }
        return n - 1;  // never dropped: the last value is the peak
    }
};
