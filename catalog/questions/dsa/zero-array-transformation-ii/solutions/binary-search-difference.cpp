#include <vector>
using namespace std;

class Solution {
public:
    int minZeroArray(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        int q = queries.size();

        // The first index the first k queries can't bring to zero, or -1 when they can bring all of them.
        auto findShort = [&](int k) {
            // diff holds only the changes: val appears at l and disappears just after r.
            vector<long long> diff(n + 1, 0);
            for (int idx = 0; idx < k; idx++) {
                int l = queries[idx][0], r = queries[idx][1], val = queries[idx][2];
                int after = r + 1;
                diff[l] += val;
                diff[after] -= val;
            }
            // A running total turns the changes into cover[i], the most that index i can lose.
            long long total = 0;
            vector<long long> cover(n, 0);
            for (int i = 0; i < n; i++) {
                total += diff[i];
                cover[i] = total;
                if (cover[i] < nums[i]) return i;
            }
            return -1;
        };

        if (findShort(q) != -1) return -1;
        // More queries never hurt, so the counts that work start at some point and run to the end.
        int lo = 0, hi = q;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            int firstShort = findShort(mid);
            if (firstShort == -1) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }
};
