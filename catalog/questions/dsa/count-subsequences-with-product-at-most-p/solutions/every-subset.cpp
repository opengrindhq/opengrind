#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countProductSubsequences(vector<int>& nums, int p) {
        const long long MOD = 1000000007LL;
        // Only short lists can finish, so 62 bits are plenty.
        int n = min((int)nums.size(), 62);
        long long count = 0;
        for (long long mask = 1; mask < (1LL << n); mask++) {
            // Each bit of mask says whether that position is taken. Starting at 1 leaves out the empty choice.
            vector<int> chosen;
            long long product = 1;
            for (int i = 0; i < n; i++) {
                if ((mask >> i) & 1) {
                    chosen.push_back(i);
                    // Past p the exact product doesn't matter, so hold it at p + 1 and it can't overflow.
                    product = min(product * nums[i], (long long)p + 1);
                }
            }
            if (product <= p) count++;
        }
        return (int)(count % MOD);
    }
};
