#include <vector>
using namespace std;

class Solution {
public:
    bool canReverseSort(vector<int>& nums) {
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            int left = nums[i];
            int right = nums[i + 1];
            if (left < right) return false;
        }
        return true;
    }
};
