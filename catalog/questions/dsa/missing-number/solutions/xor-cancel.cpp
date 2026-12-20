#include <vector>
using namespace std;

class Solution {
public:
    int missingNumber(vector<int>& nums) {
        int result = nums.size(); // n: the one number from 0 to n that is no index
        for (int i = 0; i < (int)nums.size(); i++) {
            int v = nums[i];
            result ^= i ^ v; // a number met twice cancels itself out
        }
        return result;
    }
};
