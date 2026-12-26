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
        // At every cut the smallest number goes up and the largest goes down.
        int firstUp = values[0] + k;
        int lastDown = values[n - 1] - k;
        for (int ups = 1; ups < n; ups++) {
            // The first `ups` numbers go up by k, and the rest go down by k.
            int lastUp = values[ups - 1] + k;
            int firstDown = values[ups] - k;
            int low = min(firstUp, firstDown);
            int high = max(lastUp, lastDown);
            int spread = high - low;
            best = min(best, spread);
        }
        return best;
    }
};
