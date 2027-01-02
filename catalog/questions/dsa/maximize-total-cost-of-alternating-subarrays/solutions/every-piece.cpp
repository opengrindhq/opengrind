#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalCost(vector<int>& nums) {
        int n = nums.size();
        vector<long long> best(n + 1, -(1LL << 60));  // best[i]: largest total for the first i elements
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            long long before = best[start];
            long long cost = 0;
            for (int end = start; end < n; end++) {
                int place = end - start;
                cost += place % 2 == 0 ? (long long)nums[end] : -(long long)nums[end];
                long long total = before + cost;
                int taken = end + 1;
                long long old = best[taken];
                best[taken] = max(old, total);
            }
        }
        return best[n];
    }
};
