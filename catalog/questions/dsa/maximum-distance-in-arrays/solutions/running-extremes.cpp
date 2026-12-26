#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<vector<int>>& arrays) {
        int best = 0;
        int low = arrays[0][0];
        int high = arrays[0].back();
        for (size_t i = 1; i < arrays.size(); i++) {
            // Each list is sorted, so its first value is its smallest and its last value is its largest.
            int first = arrays[i][0];
            int last = arrays[i].back();
            int up = last - low;
            int down = high - first;
            best = max(best, max(up, down));
            // Update only after measuring, so this list is never paired with itself.
            low = min(low, first);
            high = max(high, last);
        }
        return best;
    }
};
