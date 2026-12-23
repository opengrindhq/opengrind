#include <vector>
using namespace std;

class Solution {
public:
    int singleNonDuplicate(vector<int>& nums) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i], count = 0;
            for (int other : nums) {
                if (other == value) count++;
            }
            if (count == 1) return value;
        }
        return nums.back();
    }
};
