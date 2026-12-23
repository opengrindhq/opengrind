#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> fourSum(vector<int>& nums, int target) {
        set<vector<int>> found;
        int n = nums.size();
        for (int i = 0; i < n - 3; i++) {
            for (int j = i + 1; j < n - 2; j++) {
                for (int k = j + 1; k < n - 1; k++) {
                    for (int m = k + 1; m < n; m++) {
                        long long total = (long long)nums[i] + nums[j] + nums[k] + nums[m];
                        if (total == target) {
                            vector<int> group = {nums[i], nums[j], nums[k], nums[m]};
                            sort(group.begin(), group.end());
                            found.insert(group);  // sorted, so the same four values are kept once
                        }
                    }
                }
            }
        }
        return vector<vector<int>>(found.begin(), found.end());
    }
};
