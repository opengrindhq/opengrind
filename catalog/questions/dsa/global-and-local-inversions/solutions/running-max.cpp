#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool isIdealPermutation(vector<int>& nums) {
        int largestSoFar = -1;
        for (size_t i = 0; i + 2 < nums.size(); i++) {
            largestSoFar = max(largestSoFar, nums[i]);
            int later = nums[i + 2];
            // Every value up to i is at least two places before `later`, so a bigger one there is
            // out of order with it and is not its neighbour.
            if (largestSoFar > later) {
                return false;
            }
        }
        return true;
    }
};
