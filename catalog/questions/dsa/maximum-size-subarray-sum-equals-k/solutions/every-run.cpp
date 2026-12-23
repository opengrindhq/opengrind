#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubarrayWithSum(vector<int>& nums, int k) {
        int n = nums.size();
        int best = 0;
        for (int start = 0; start < n; start++) {
            long long total = 0;
            for (int end = start; end < n; end++) {
                total += nums[end];  // the sum of the run from start to end
                if (total == k) {
                    int length = end - start + 1;
                    best = max(best, length);
                }
            }
        }
        return best;
    }
};
