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
            // nums[i - gap] is now far enough away to pair with nums[i].
            seen.insert(nums[i - gap]);
            auto it = seen.lower_bound(nums[i]);
            if (it != seen.end()) best = min(best, *it - nums[i]);
            if (it != seen.begin()) best = min(best, nums[i] - *prev(it));
        }
        return best;
    }
};
