#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxLength(vector<int>& ribbons, int k) {
        int lo = 0, hi = 0;
        for (int r : ribbons) hi = max(hi, r);
        while (lo < hi) {
            int mid = lo + (hi - lo + 1) / 2;
            long long total = 0;
            for (int r : ribbons) total += r / mid;
            if (total >= k) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }
};
