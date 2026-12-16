#include <vector>
using namespace std;

class Solution {
public:
    int search(vector<int>& nums, int target) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value == target) {
                return i;
            }
        }
        return -1;
    }
};
