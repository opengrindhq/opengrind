#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAscendingSum(vector<int>& nums) {
        int n = nums.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                bool rising = true;
                for (int k = start; k < end && rising; k++) {
                    rising = nums[k] < nums[k + 1];
                }
                if (rising) {
                    int total = 0;
                    for (int k = start; k <= end; k++) {
                        total += nums[k];
                    }
                    best = max(best, total);
                }
            }
        }
        return best;
    }
};
