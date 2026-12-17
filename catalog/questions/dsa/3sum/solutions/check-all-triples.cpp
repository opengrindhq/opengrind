#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> threeSum(vector<int>& nums) {
        set<vector<int>> found;
        int n = nums.size();
        for (int i = 0; i + 2 < n; i++) {
            for (int j = i + 1; j + 1 < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    int total = nums[i] + nums[j] + nums[k];
                    if (total == 0) {
                        vector<int> triple = {nums[i], nums[j], nums[k]};
                        sort(triple.begin(), triple.end());
                        found.insert(triple); // sorted, so the same three values are kept once
                    }
                }
            }
        }
        return vector<vector<int>>(found.begin(), found.end());
    }
};
