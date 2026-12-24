#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countSmaller(vector<int>& nums) {
        vector<int> ordered;  // values to the right of the current position, kept sorted
        vector<int> counts(nums.size(), 0);
        for (int i = (int)nums.size() - 1; i >= 0; i--) {
            // the first place whose value is not smaller
            int place = (int)(lower_bound(ordered.begin(), ordered.end(), nums[i]) - ordered.begin());
            counts[i] = place;
            ordered.insert(ordered.begin() + place, nums[i]);
        }
        return counts;
    }
};
