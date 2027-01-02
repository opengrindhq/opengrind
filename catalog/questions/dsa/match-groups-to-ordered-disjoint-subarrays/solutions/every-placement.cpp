#include <vector>
using namespace std;

class Solution {
    bool fits(const vector<int>& nums, const vector<int>& group, int start) {
        for (int t = 0; t < (int)group.size(); t++) {
            if (nums[start + t] != group[t]) return false;
        }
        return true;
    }

    // Can group g and every group after it be placed from index pos on?
    bool place(const vector<vector<int>>& groups, const vector<int>& nums, int g, int pos) {
        if (g == (int)groups.size()) return true;
        const vector<int>& group = groups[g];
        int size = group.size();
        for (int start = pos; start + size <= (int)nums.size(); start++) {
            if (fits(nums, group, start)) {
                int after = start + size;  // where the next group may begin
                bool rest = place(groups, nums, g + 1, after);
                if (rest) return true;
            }
        }
        return false;
    }

public:
    bool canChoose(vector<vector<int>>& groups, vector<int>& nums) {
        return place(groups, nums, 0, 0);
    }
};
