#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxFrequency(vector<int>& nums, int k) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        int best = 0;
        for (int right = 0; right < (int)values.size(); right++) {
            int target = values[right], cost = 0, size = 0;
            for (int left = right; left >= 0; left--) {
                // values[left] joins the group: it needs this many steps to reach the target.
                cost += target - values[left];
                if (cost > k) break;
                size = right - left + 1;
            }
            best = max(best, size);
        }
        return best;
    }
};
