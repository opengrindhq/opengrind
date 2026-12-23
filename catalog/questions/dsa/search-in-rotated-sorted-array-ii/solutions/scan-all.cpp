#include <vector>
using namespace std;

class Solution {
public:
    bool search(vector<int>& nums, int target) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value == target) return true;
        }
        return false;
    }
};
