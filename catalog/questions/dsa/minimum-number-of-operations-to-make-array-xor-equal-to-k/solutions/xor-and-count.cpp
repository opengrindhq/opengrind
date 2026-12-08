#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int k) {
        int diff = k;
        for (int x : nums) diff ^= x;
        return __builtin_popcount(diff);
    }
};
