#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimizeMax(vector<int>& nums, int p) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int low = 0, high = values.back() - values.front();
        while (low < high) {
            int limit = low + (high - low) / 2;
            // Pair each value with the next one whenever their gap fits. No other choice makes more pairs.
            int pairs = 0;
            size_t i = 0;
            while (i + 1 < values.size()) {
                int left = values[i];
                int right = values[i + 1];
                int gap = right - left;
                if (gap <= limit) {
                    pairs++;
                    i += 2;  // both values are used
                } else {
                    i++;
                }
            }
            if (pairs >= p) {
                high = limit;  // every bigger limit works too; this one may still be the smallest
            } else {
                low = limit + 1;  // too small, so every smaller limit is too
            }
        }
        return low;
    }
};
