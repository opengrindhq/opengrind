#include <vector>
using namespace std;

class Solution {
public:
    int countRangeSum(vector<int>& nums, int lower, int upper) {
        vector<long long> prefix(nums.size() + 1, 0);
        for (size_t i = 0; i < nums.size(); i++) prefix[i + 1] = prefix[i] + nums[i];
        vector<long long> merged(prefix.size());
        return (int)countPairs(prefix, merged, 0, prefix.size(), lower, upper);
    }

private:
    long long countPairs(vector<long long>& prefix, vector<long long>& merged, size_t lo, size_t hi,
                         long long lower, long long upper) {
        if (hi - lo <= 1) return 0;
        size_t mid = (lo + hi) / 2;
        long long inside = countPairs(prefix, merged, lo, mid, lower, upper)
                         + countPairs(prefix, merged, mid, hi, lower, upper);
        // Both halves are sorted now. For each right total, count the left totals in its window.
        // The right totals only grow, so first and past only move forward.
        long long crossing = 0;
        size_t first = lo, past = lo;
        for (size_t j = mid; j < hi; j++) {
            long long right = prefix[j];
            long long least = right - upper;
            long long most = right - lower;
            while (first < mid && prefix[first] < least) first++;
            while (past < mid && prefix[past] <= most) past++;
            long long matches = (long long)(past - first);
            crossing += matches;
        }
        size_t i = lo, k = mid, t = lo;
        while (i < mid && k < hi) merged[t++] = prefix[i] <= prefix[k] ? prefix[i++] : prefix[k++];
        while (i < mid) merged[t++] = prefix[i++];
        while (k < hi) merged[t++] = prefix[k++];
        for (size_t p = lo; p < hi; p++) prefix[p] = merged[p];
        return inside + crossing;
    }
};
