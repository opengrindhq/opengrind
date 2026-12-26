#include <vector>

using namespace std;

class Solution {
public:
    long long maxStrength(vector<int>& nums) {
        int n = nums.size();
        long long best = 0;
        for (int mask = 1; mask < (1 << n); mask++) {
            long long product = 1;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    product *= nums[i];
                }
            }
            // The first group sets best, because every product may be negative.
            if (mask == 1 || product > best) {
                best = product;
            }
        }
        return best;
    }
};
