#include <vector>
using namespace std;

class Solution {
public:
    int minSubarray(vector<int>& nums, int p) {
        int n = nums.size();
        long long total = 0;  // up to 10^14, past 32 bits
        for (int x : nums) total += x;
        if (total % p == 0) return 0;
        int best = -1;
        for (int start = 0; start < n; start++) {
            long long removed = 0;
            for (int end = start; end < n; end++) {
                removed += nums[end];
                long long kept = total - removed;  // the sum of the values left over
                long long leftover = kept % p;
                int length = end - start + 1;
                bool works = length < n && leftover == 0;  // never the whole list
                if (works && (best == -1 || length < best)) best = length;
            }
        }
        return best;
    }
};
