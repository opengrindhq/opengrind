#include <vector>
using namespace std;

class Solution {
public:
    int minOrAfterOperations(vector<int>& nums, int k) {
        int n = nums.size();
        // Fewest merges that leave every value using only allowed bits; a piece closes as soon as its AND fits.
        auto fits = [&](int allowed) {
            int segments = 0;
            int cur = -1;  // all bits set
            for (int x : nums) {
                cur &= x;
                if ((cur & ~allowed) == 0) {
                    segments++;
                    cur = -1;
                }
            }
            if (segments == 0) return false;
            return n - segments <= k;
        };
        int ans = (1 << 30) - 1;
        for (int bit = 29; bit >= 0; bit--) {
            int candidate = ans & ~(1 << bit);
            if (fits(candidate)) ans = candidate;
        }
        return ans;
    }
};
