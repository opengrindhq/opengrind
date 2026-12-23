#include <vector>
using namespace std;

class Solution {
public:
    int upperBound(vector<int>& nums, int x) {
        for (int i = 0; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (value > x) return i;
        }
        return (int)nums.size();
    }
};
