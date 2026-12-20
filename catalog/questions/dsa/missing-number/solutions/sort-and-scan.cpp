#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int missingNumber(vector<int>& nums) {
        sort(nums.begin(), nums.end()); // in place: the values now run up from the smallest
        for (int i = 0; i < (int)nums.size(); i++) {
            int v = nums[i];
            if (v != i) { // position i should hold i; it holds more, so i is the hole
                return i;
            }
        }
        return nums.size(); // every position held its own number, so n is the one missing
    }
};
