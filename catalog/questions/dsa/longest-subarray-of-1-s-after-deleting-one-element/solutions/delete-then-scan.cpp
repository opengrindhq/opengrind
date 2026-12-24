#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarray(vector<int>& nums) {
        int best = 0;
        for (int skip = 0; skip < (int)nums.size(); skip++) {  // try removing each element in turn
            int run = 0;
            int longest = 0;  // the longest run of 1s left by this removal
            for (int k = 0; k < (int)nums.size(); k++) {
                if (k == skip) continue;  // the removed element is skipped, so the 1s on either side join up
                if (nums[k] == 1) {
                    run++;
                    longest = max(longest, run);
                } else {
                    run = 0;
                }
            }
            best = max(best, longest);
        }
        return best;
    }
};
