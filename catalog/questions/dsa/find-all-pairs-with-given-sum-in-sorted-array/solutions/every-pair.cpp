#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findPairsWithSum(vector<int>& nums, int target) {
        vector<vector<int>> result;
        int n = (int)nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = nums[i] + nums[j];
                if (total == target) result.push_back({nums[i], nums[j]});
            }
        }
        return result;
    }
};
