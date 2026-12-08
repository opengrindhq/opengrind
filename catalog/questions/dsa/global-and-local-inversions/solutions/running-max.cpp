#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool isIdealPermutation(vector<int>& nums) {
        int largestSoFar = -1;
        for (size_t i = 0; i + 2 < nums.size(); i++) {
            largestSoFar = max(largestSoFar, nums[i]);
            // A value two or more places before this one that is bigger means a non-neighbour inversion.
            if (largestSoFar > nums[i + 2]) {
                return false;
            }
        }
        return true;
    }
};
