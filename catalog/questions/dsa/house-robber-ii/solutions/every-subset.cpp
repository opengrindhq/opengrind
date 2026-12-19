#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rob(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (long long mask = 0; mask < (1LL << n); mask++) {
            bool ok = true;
            int total = 0;
            for (int i = 0; i < n; i++) {
                if (mask >> i & 1) {
                    if (n > 1 && (mask >> ((i + 1) % n) & 1)) {
                        ok = false;
                        break;
                    }
                    total += nums[i];
                }
            }
            if (ok) {
                best = max(best, total);
            }
        }
        return best;
    }
};
