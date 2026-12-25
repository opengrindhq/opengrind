#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    int maxAbsoluteSum(vector<int>& nums) {
        int best = 0;
        int n = nums.size();
        for (int left = 0; left < n; left++) {
            int total = 0;
            for (int right = left; right < n; right++) {
                total += nums[right];
                best = max(best, abs(total));
            }
        }
        return best;
    }
};
