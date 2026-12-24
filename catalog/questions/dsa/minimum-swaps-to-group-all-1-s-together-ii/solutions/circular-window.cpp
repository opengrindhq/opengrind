#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(vector<int>& nums) {
        int n = nums.size();
        int ones = 0;
        for (int x : nums) ones += x;
        if (ones == 0) return 0;
        int inside = 0;
        for (int i = 0; i < ones; i++) inside += nums[i];
        int best = inside;
        for (int start = 1; start < n; start++) {
            // The window moves one step: one position joins at its end, and the one before its start leaves.
            int end = (start + ones - 1) % n;
            int entering = nums[end];
            int leaving = nums[start - 1];
            inside += entering - leaving;
            best = max(best, inside);
        }
        return ones - best;
    }
};
