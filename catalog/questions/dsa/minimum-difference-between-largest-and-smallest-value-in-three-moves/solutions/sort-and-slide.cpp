#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minDifference(vector<int>& nums) {
        if (nums.size() <= 4) return 0;
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int n = values.size();
        int best = values[n - 1] - values[0];
        for (int p = 0; p < 4; p++) {
            best = min(best, values[n - 4 + p] - values[p]);
        }
        return best;
    }
};
