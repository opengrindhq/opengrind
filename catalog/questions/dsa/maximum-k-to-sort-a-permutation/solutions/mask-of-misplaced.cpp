#include <vector>
using namespace std;

class Solution {
public:
    int maximumKToSort(vector<int>& nums) {
        int mask = -1;
        bool moved = false;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] != i) {
                mask &= nums[i];
                moved = true;
            }
        }
        return moved ? mask : 0;
    }
};
