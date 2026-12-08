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
            int total = values[lo] + values[hi];
            if (total < k) {
                best = max(best, total);
                lo++;
            } else {
                hi--;
            }
        }
        return best;
    }
};
