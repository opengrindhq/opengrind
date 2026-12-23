#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallestRange(vector<vector<int>>& nums) {
        set<int> lows;
        for (auto& row : nums) lows.insert(row.begin(), row.end());
        // {width, low, high} of the narrowest range so far.
        vector<int> best;
        for (int low : lows) {
            // In each list, pick the first number at low or above.
            vector<int> picks;
            for (int i = 0; i < (int)nums.size(); i++) {
                vector<int>& row = nums[i];
                int at = lower_bound(row.begin(), row.end(), low) - row.begin();
                if (at == (int)row.size()) break;
                picks.push_back(row[at]);
            }
            if (picks.size() < nums.size()) continue;
            int high = *max_element(picks.begin(), picks.end());
            int width = high - low;
            if (best.empty() || width < best[0] || (width == best[0] && low < best[1])) {
                best = {width, low, high};
            }
        }
        return {best[1], best[2]};
    }
};
