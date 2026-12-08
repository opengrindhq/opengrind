#include <vector>
using namespace std;

class Solution {
public:
    int minZeroArray(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        int q = queries.size();

        // True when the first k queries can bring every element down to zero.
        auto zeroedAfter = [&](int k) {
            vector<long long> diff(n + 1, 0);
            for (int idx = 0; idx < k; idx++) {
                int l = queries[idx][0], r = queries[idx][1], val = queries[idx][2];
                diff[l] += val;
                diff[r + 1] -= val;
            }
            long long total = 0;
            for (int i = 0; i < n; i++) {
                total += diff[i];
                if (total < nums[i]) return false;
            }
            return true;
        };

        // More queries never hurt, so the valid counts start at some point and run to the end.
        if (!zeroedAfter(q)) return -1;
        int lo = 0, hi = q;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (zeroedAfter(mid)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
};
