#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    int longestAlternatingSubarray(vector<int>& nums, int threshold) {
        int best = 0;
        int run = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            int x = nums[i];
            if (x > threshold) {
                run = 0;
            } else if (run > 0 && x % 2 != nums[i - 1] % 2) {
                run++;
            } else if (x % 2 == 0) {
                run = 1;
            } else {
                run = 0;
            }
            best = max(best, run);
        }
        return best;
    }
};
