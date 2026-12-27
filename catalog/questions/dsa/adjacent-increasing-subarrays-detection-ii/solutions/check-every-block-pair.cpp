#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxIncreasingSubarrays(vector<int>& nums) {
        int n = (int)nums.size();
        int best = 0;
        for (int a = 0; a < n; a++) {
            // longest: the largest k that works when the first block starts at position a.
            int longest = 0;
            for (int k = 1; k <= n; k++) {
                int b = a + k;
                if (b + k > n) {
                    break;
                }
                bool firstOk = rises(nums, a, k);
                bool secondOk = rises(nums, b, k);
                if (firstOk && secondOk) {
                    longest = k;
                }
            }
            best = max(best, longest);
        }
        return best;
    }

private:
    // Is each number in the block larger than the one before it?
    bool rises(vector<int>& nums, int start, int k) {
        for (int t = start; t < start + k - 1; t++) {
            if (nums[t] >= nums[t + 1]) {
                return false;
            }
        }
        return true;
    }
};
