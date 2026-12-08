#include <vector>
using namespace std;

class Solution {
public:
    int subsetXORSum(vector<int>& nums) {
        int combined = 0;
        for (int x : nums) {
            combined |= x;
        }
        int shift = (int)nums.size() - 1;
        return combined * (1 << shift);
    }
};
