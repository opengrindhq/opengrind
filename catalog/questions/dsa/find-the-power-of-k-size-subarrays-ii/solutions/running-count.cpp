#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultsArray(vector<int>& nums, int k) {
        vector<int> results;
        int streak = 0;  // how many values in a row, ending here, each rose by exactly one
        for (int i = 0; i < (int)nums.size(); i++) {
            streak = (i > 0 && nums[i] == nums[i - 1] + 1) ? streak + 1 : 1;
            if (i >= k - 1) results.push_back(streak >= k ? nums[i] : -1);
        }
        return results;
    }
};
