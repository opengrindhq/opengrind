#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int smallestRangeIi(vector<int>& nums, int k) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        int best = values[n - 1] - values[0];
        for (int i = 0; i + 1 < n; i++) {
            int low = min(values[0] + k, values[i + 1] - k);
            int high = max(values[i] + k, values[n - 1] - k);
            best = min(best, high - low);
        }
        return best;
    }
};
