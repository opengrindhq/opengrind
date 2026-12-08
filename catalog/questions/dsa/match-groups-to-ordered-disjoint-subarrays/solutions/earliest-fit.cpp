#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool canChoose(vector<vector<int>>& groups, vector<int>& nums) {
        size_t pos = 0;
        for (const vector<int>& group : groups) {
            bool placed = false;
            for (size_t s = pos; s + group.size() <= nums.size(); s++) {
                if (equal(group.begin(), group.end(), nums.begin() + s)) {
                    pos = s + group.size();
                    placed = true;
                    break;
                }
            }
            if (!placed) return false;
        }
        return true;
    }
};
