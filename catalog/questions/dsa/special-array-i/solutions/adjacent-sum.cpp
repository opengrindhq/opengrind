#include <vector>
using namespace std;

class Solution {
public:
    bool isArraySpecial(vector<int>& nums) {
        for (size_t i = 1; i < nums.size(); i++) {
            // The sum of two numbers is odd exactly when one is even and the other is odd.
            if ((nums[i - 1] + nums[i]) % 2 == 0) return false;
        }
        return true;
    }
};
