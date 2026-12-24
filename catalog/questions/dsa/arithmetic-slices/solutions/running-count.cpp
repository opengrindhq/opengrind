#include <vector>
using namespace std;

class Solution {
public:
    int numberOfArithmeticSlices(vector<int>& nums) {
        int total = 0;
        int run = 0;  // how many arithmetic parts end at the current value
        for (size_t i = 2; i < nums.size(); i++) {
            int before = nums[i - 1] - nums[i - 2];
            int gap = nums[i] - nums[i - 1];
            if (gap == before) {
                // Every part that ended at the previous value takes in this one, and the last three values are a new part.
                run++;
                total += run;
            } else {
                run = 0;
            }
        }
        return total;
    }
};
