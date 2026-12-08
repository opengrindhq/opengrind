#include <vector>
using namespace std;

class Solution {
public:
    bool canReverseSort(vector<int>& nums) {
        for (size_t i = 0; i + 1 < nums.size(); i++) {
            if (nums[i] < nums[i + 1]) return false;
        }
        return true;
    }
};
