#include <vector>
using namespace std;

class Solution {
public:
    int sumIndicesWithKSetBits(vector<int>& nums, int k) {
        int total = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int ones = __builtin_popcount(i);
            if (ones == k) {
                total += nums[i];
            }
        }
        return total;
    }
};
