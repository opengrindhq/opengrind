#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestRangeIi(vector<int>& nums, int k) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        // Every number moving the same way leaves the spread unchanged.
        int noCut = values[n - 1] - values[0];
        int best = noCut;
        for (int ups = 1; ups < n; ups++) {
            // The first `ups` numbers go up by k, and the rest go down by k.
            vector<int> moved(n);
            for (int j = 0; j < n; j++) {
                moved[j] = j < ups ? values[j] + k : values[j] - k;
            }
            int low = *min_element(moved.begin(), moved.end());
            int high = *max_element(moved.begin(), moved.end());
            int spread = high - low;
            best = min(best, spread);
        }
        return best;
    }
};
