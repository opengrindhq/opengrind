#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> findSubsequences(vector<int>& nums) {
        vector<vector<int>> found;
        vector<int> path;
        extend(nums, 0, path, found);
        return found;
    }

private:
    void extend(vector<int>& nums, int start, vector<int>& path, vector<vector<int>>& found) {
        if (path.size() >= 2) {
            found.push_back(path);
        }
        set<int> tried;
        for (int i = start; i < (int)nums.size(); i++) {
            int value = nums[i];
            if (!path.empty() && value < path.back()) continue;
            if (tried.count(value)) continue;
            tried.insert(value);
            path.push_back(value);
            extend(nums, i + 1, path, found);
            path.pop_back();
        }
    }
};
