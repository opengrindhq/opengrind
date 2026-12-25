#include <vector>
using namespace std;

class Solution {
public:
    int subsetXORSum(vector<int>& nums) {
        int half = 1 << ((int)nums.size() - 1);  // half the number of subsets
        int combined = 0;
        for (int x : nums) {
            combined |= x;
        }
        return combined * half;
    }
};
