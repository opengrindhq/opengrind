#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarray(vector<int>& nums) {
        int top = *max_element(nums.begin(), nums.end());
        int best = 0, run = 0;
        for (int x : nums) {
            run = (x == top) ? run + 1 : 0;
            best = max(best, run);
        }
        return best;
    }
};
