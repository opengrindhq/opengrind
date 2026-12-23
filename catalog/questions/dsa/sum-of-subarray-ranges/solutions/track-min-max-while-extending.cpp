#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long subArrayRanges(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            for (int end = start; end < n; end++) {
                int value = nums[end];
                low = min(low, value);
                high = max(high, value);
                long long gap = (long long)high - low;
                total += gap;
            }
        }
        return total;
    }
};
