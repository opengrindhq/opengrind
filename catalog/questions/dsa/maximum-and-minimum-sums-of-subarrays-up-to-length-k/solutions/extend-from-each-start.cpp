#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMaxSubarraySum(vector<int>& nums, int k) {
        int n = nums.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            for (int end = start; end < min(n, start + k); end++) {
                int value = nums[end];
                low = min(low, value);
                high = max(high, value);
                int added = high + low;
                total += added;
            }
        }
        return total;
    }
};
