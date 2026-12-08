#include <vector>
using namespace std;

class Solution {
public:
    int maxOperations(vector<int>& nums) {
        int target = nums[0] + nums[1];
        int count = 0;
        for (size_t i = 0; i + 1 < nums.size(); i += 2) {
            if (nums[i] + nums[i + 1] != target) {
                break;
            }
            count++;
        }
        return count;
    }
};
