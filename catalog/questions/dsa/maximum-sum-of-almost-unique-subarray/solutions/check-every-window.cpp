#include <algorithm>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxSum(vector<int>& nums, int m, int k) {
        long long best = 0;
        for (int start = 0; start < (int)nums.size() - k + 1; start++) {
            // Rebuild the window from scratch: its different values and its sum.
            unordered_set<int> seen;
            long long total = 0;
            for (int i = start; i < start + k; i++) {
                seen.insert(nums[i]);
                total += nums[i];
            }
            if ((int)seen.size() >= m) best = max(best, total);
        }
        return best;
    }
};
