#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long countSubarrays(vector<int>& nums, int minK, int maxK) {
        long long total = 0;
        int n = (int)nums.size();
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            for (int end = start; end < n; end++) {
                low = min(low, nums[end]);
                high = max(high, nums[end]);
                if (low == minK && high == maxK) total++;
            }
        }
        return total;
    }
};
