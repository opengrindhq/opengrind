#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canJump(vector<int>& nums) {
        int last = (int)nums.size() - 1;
        int reach = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (i > reach) {
                return false;
            }
            int far = i + nums[i];  // where the longest jump from here lands
            reach = max(reach, far);
            if (reach >= last) {
                return true;
            }
        }
        return false;
    }
};
