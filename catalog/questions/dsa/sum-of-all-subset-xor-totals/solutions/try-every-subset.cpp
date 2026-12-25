#include <vector>
using namespace std;

class Solution {
public:
    int subsetXORSum(vector<int>& nums) {
        int n = (int)nums.size();
        int total = 0;
        for (int mask = 0; mask < (1 << n); mask++) {  // bit i of mask says whether nums[i] is chosen
            int chosenXor = 0;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    chosenXor ^= nums[i];
                }
            }
            total += chosenXor;
        }
        return total;
    }
};
