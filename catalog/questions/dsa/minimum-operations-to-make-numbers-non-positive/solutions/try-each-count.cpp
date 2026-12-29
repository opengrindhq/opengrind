#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums, int x, int y) {
        int gap = x - y;  // what a pick takes on top of the y every number loses
        for (int k = 0; ; k++) {
            long long base = (long long)k * y;  // k operations take this off every number
            long long picks = 0;
            for (int v : nums) {
                long long rem = v - base;
                if (rem > 0) picks += (rem + gap - 1) / gap;  // round up: a leftover of 1 still costs a pick
            }
            if (picks <= k) return k;
        }
    }
};
