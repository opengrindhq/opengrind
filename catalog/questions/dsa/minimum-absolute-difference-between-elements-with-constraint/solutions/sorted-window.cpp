#include <algorithm>
#include <iterator>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int minAbsoluteDifference(vector<int>& nums, int x) {
        int n = nums.size();
        // A position never pairs with itself, so the gap is at least 1.
        int gap = max(x, 1);
        int best = 2000000000;
        multiset<int> seen;
        for (int i = gap; i < n; i++) {
            int ready = i - gap;  // this position is now far enough away to pair with i
            seen.insert(nums[ready]);
            int value = nums[i];
            auto it = seen.lower_bound(value);
            if (it != seen.end()) {
                int above = *it;
                int up = above - value;
                best = min(best, up);
            }
            if (it != seen.begin()) {
                int below = *prev(it);
                int down = value - below;
                best = min(best, down);
            }
        }
        return best;
    }
};
