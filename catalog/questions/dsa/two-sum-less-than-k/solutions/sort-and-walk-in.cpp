#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int twoSumLessThanK(vector<int>& nums, int k) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int lo = 0, hi = (int)values.size() - 1;
        int best = -1;
        while (lo < hi) {
            int small = values[lo], large = values[hi];
            int total = small + large;
            if (total < k) {
                // large is the biggest partner left, so small can do no better.
                best = max(best, total);
                lo++;
            } else {
                // small is the smallest partner left, so large is too big for every number left.
                hi--;
            }
        }
        return best;
    }
};
