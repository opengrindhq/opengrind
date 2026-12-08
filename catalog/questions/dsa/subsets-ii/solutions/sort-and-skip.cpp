#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    void build(const vector<int>& nums, int start, vector<int>& path, vector<vector<int>>& out) {
        out.push_back(path);
        for (int i = start; i < (int)nums.size(); i++) {
            // Equal values are next to each other, so a repeat at this level would start the same subset again.
            if (i > start && nums[i] == nums[i - 1]) continue;
            path.push_back(nums[i]);
            build(nums, i + 1, path, out);
            path.pop_back();
        }
    }

public:
    vector<vector<int>> subsetsWithDup(vector<int>& nums) {
        vector<int> sorted = nums;
        sort(sorted.begin(), sorted.end());
        vector<vector<int>> out;
        vector<int> path;
        build(sorted, 0, path, out);
        return out;
    }
};
