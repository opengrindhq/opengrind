#include <vector>
using namespace std;

class Solution {
public:
    int smallestEqual(vector<int>& nums) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            int remainder = i % 10;
            if (remainder == value) return i;
        }
        return -1;
    }
};
