#include <vector>
using namespace std;

class Solution {
public:
    int incremovableSubarrayCount(vector<int>& nums) {
        int n = nums.size();
        int count = 0;
        // Take out nums[l..r] for every l and r, join the rest, and check that it rises all the way.
        for (int l = 0; l < n; l++) {
            int found = 0;
            for (int r = l; r < n; r++) {
                vector<int> rest(nums.begin(), nums.begin() + l);
                rest.insert(rest.end(), nums.begin() + r + 1, nums.end());
                bool rises = true;
                for (int i = 1; i < (int)rest.size(); i++) {
                    if (rest[i - 1] >= rest[i]) {
                        rises = false;
                        break;
                    }
                }
                if (rises) found++;
            }
            count += found;
        }
        return count;
    }
};
