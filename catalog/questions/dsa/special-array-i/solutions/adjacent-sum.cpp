#include <vector>
using namespace std;

class Solution {
public:
    bool isArraySpecial(vector<int>& nums) {
        for (size_t i = 1; i < nums.size(); i++) {
            // Two whole numbers have different parity exactly when their sum is odd.
            if ((nums[i - 1] + nums[i]) % 2 == 0) return false;
        }
        return true;
    }
};
