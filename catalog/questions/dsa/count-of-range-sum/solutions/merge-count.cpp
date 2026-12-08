#include <vector>
using namespace std;

class Solution {
public:
    int countRangeSum(vector<int>& nums, int lower, int upper) {
        vector<long long> prefix(nums.size() + 1, 0);
        for (size_t i = 0; i < nums.size(); i++) prefix[i + 1] = prefix[i] + nums[i];
        vector<long long> scratch(prefix.size());
        return (int)countPairs(prefix, scratch, 0, prefix.size(), lower, upper);
    }

private:
    long long countPairs(vector<long long>& a, vector<long long>& scratch, size_t lo, size_t hi,
                         long long lower, long long upper) {
        if (hi - lo <= 1) return 0;
        size_t mid = (lo + hi) / 2;
        long long count = countPairs(a, scratch, lo, mid, lower, upper)
                        + countPairs(a, scratch, mid, hi, lower, upper);
        // Both halves are sorted now. For each right total, count the left totals in its window.
        size_t from = lo, to = lo;
        for (size_t j = mid; j < hi; j++) {
            while (from < mid && a[from] < a[j] - upper) from++;
            while (to < mid && a[to] <= a[j] - lower) to++;
            count += (long long)(to - from);
        }
        size_t i = lo, k = mid, t = lo;
        while (i < mid && k < hi) scratch[t++] = a[i] <= a[k] ? a[i++] : a[k++];
        while (i < mid) scratch[t++] = a[i++];
        while (k < hi) scratch[t++] = a[k++];
        for (size_t p = lo; p < hi; p++) a[p] = scratch[p];
        return count;
    }
};
