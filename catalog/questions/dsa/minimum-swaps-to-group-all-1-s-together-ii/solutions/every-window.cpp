#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minSwaps(vector<int>& nums) {
        // Count the ones in every place the block could go, from scratch each time.
        int n = nums.size();
        int ones = 0;
        for (int x : nums) ones += x;
        int best = 0;
        for (int start = 0; start < n; start++) {
            int inside = 0;
            for (int j = 0; j < ones; j++) {
                int i = (start + j) % n;
                inside += nums[i];
            }
            best = max(best, inside);
        }
        return ones - best;
    }
};
