#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long continuousSubarrays(vector<int>& nums) {
        int n = nums.size();
        long long total = 0;
        for (int start = 0; start < n; start++) {
            int low = nums[start], high = nums[start];
            int count = 0;  // the runs from this start that count
            for (int end = start; end < n; end++) {
                low = min(low, nums[end]);
                high = max(high, nums[end]);
                int span = high - low;
                if (span > 2) {
                    break;  // every longer run holds these two values too
                }
                count++;
            }
            total += count;
        }
        return total;
    }
};
