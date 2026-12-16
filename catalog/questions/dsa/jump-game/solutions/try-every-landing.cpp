#include <vector>
using namespace std;

class Solution {
public:
    bool canJump(vector<int>& nums) {
        int last = (int)nums.size() - 1;
        vector<bool> seen(nums.size(), false);
        seen[0] = true;
        vector<int> toVisit = {0};
        while (!toVisit.empty()) {
            int i = toVisit.back();
            toVisit.pop_back();
            if (i == last) {
                return true;
            }
            for (int step = 1; step <= nums[i]; step++) {
                int j = i + step;
                if (j > last) {
                    break;
                }
                if (!seen[j]) {
                    seen[j] = true;
                    toVisit.push_back(j);
                }
            }
        }
        return false;
    }
};
