#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumOr(vector<int>& nums, int k) {
        int n = nums.size();
        long long best = 0;
        for (int i = 0; i < n; i++) {
            long long others = 0;
            for (int j = 0; j < n; j++) {
                if (j != i) {
                    others |= nums[j];
                }
            }
            // Shifted as a 64-bit number: the result can pass 32 bits.
            long long doubled = (long long)nums[i] << k;
            long long candidate = others | doubled;
            best = max(best, candidate);
        }
        return best;
    }
};
