#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPartitionValue(vector<int>& nums, int k) {
        int n = nums.size();
        const int NEG = INT_MIN / 2;  // marks a prefix that can't be split into this many parts
        vector<int> prev(n + 1, NEG);
        prev[0] = 0;
        for (int parts = 1; parts <= k; parts++) {
            // cur[end] is the best total for the first end numbers in this many parts; prev is for one part fewer.
            vector<int> cur(n + 1, NEG);
            for (int end = parts; end <= n; end++) {
                int lo = nums[end - 1], hi = nums[end - 1], total = 0;
                for (int start = end - 1; start >= parts - 1; start--) {
                    // The last part now runs from start to end - 1.
                    int x = nums[start];
                    total += x;
                    lo = min(lo, x);
                    hi = max(hi, x);
                    int before = prev[start];
                    if (before != NEG) {
                        int value = total - lo + hi;
                        int together = before + value;
                        cur[end] = max(cur[end], together);
                    }
                }
            }
            prev = cur;
        }
        return prev[n];
    }
};
