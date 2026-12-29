#include <vector>
using namespace std;

class Solution {
public:
    int minOrAfterOperations(vector<int>& nums, int k) {
        int n = nums.size();
        // Fewest merges that leave every value using only allowed bits; a piece closes as soon as its AND fits.
        auto fits = [&](int allowed) {
            int pieces = 0;
            int cur = -1;  // all bits set
            for (int x : nums) {
                cur &= x;
                if ((cur & ~allowed) == 0) {
                    pieces++;
                    cur = -1;
                }
            }
            if (pieces == 0) return false;
            return n - pieces <= k;
        };
        int ans = (1 << 30) - 1;
        for (int bit = 29; bit >= 0; bit--) {
            int candidate = ans & ~(1 << bit);
            if (fits(candidate)) ans = candidate;
        }
        return ans;
    }
};
