#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // The times start to end - 1 share one size, the largest need among them.
    long long waste(const vector<int>& nums, int start, int end) {
        long long size = 0;
        long long need = 0;
        for (int t = start; t < end; t++) {
            size = max(size, (long long)nums[t]);
            need += nums[t];
        }
        return size * (end - start) - need;
    }

    // Least waste for the times from start on, with this many resizes left.
    long long least(const vector<int>& nums, int start, int left) {
        int n = nums.size();
        long long whole = waste(nums, start, n);
        if (left == 0) return whole;
        long long best = whole;
        for (int end = start + 1; end < n; end++) {
            long long first = waste(nums, start, end);
            long long rest = least(nums, end, left - 1);
            long long total = first + rest;
            best = min(best, total);
        }
        return best;
    }

public:
    int minSpaceWastedKResizing(vector<int>& nums, int k) {
        return (int)least(nums, 0, k);
    }
};
