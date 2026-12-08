#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultsArray(vector<int>& nums, int k) {
        vector<int> result;
        int run = 0;  // values in a row, ending here, that each step up by exactly one
        for (int i = 0; i < (int)nums.size(); i++) {
            if (i > 0 && nums[i] == nums[i - 1] + 1) {
                run++;
            } else {
                run = 1;
            }
            if (i >= k - 1) {
                result.push_back(run >= k ? nums[i] : -1);
            }
        }
        return result;
    }
};
