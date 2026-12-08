#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int subarrayAndXor(vector<int>& nums, int k) {
        int result = 0;
        for (int bit = 0; bit < 30; bit++) {
            long long run = 0, total = 0;
            for (int x : nums) {
                if ((x >> bit) & 1) {
                    run++;
                    total += min(run, (long long)k);
                } else {
                    run = 0;
                }
            }
            if (total % 2 == 1) result |= 1 << bit;
        }
        return result;
    }
};
