#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<int>& ribbons, int k) {
        int lo = 0, hi = 0;  // lo is 0 (no length works yet) or a length that works
        for (int r : ribbons) hi = max(hi, r);
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;  // rounded up, so mid is always above lo
            long long total = 0;
            for (int r : ribbons) total += r / mid;
            if (total >= k) {
                lo = mid;  // mid works, so every shorter length does too; mid may still be the longest
            } else {
                hi = mid - 1;  // mid gives too few, so every longer length does too
            }
        }
        return lo;
    }
};
