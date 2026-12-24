#include <vector>
using namespace std;

class Solution {
public:
    bool checkPossibility(vector<int>& nums) {
        bool changed = false;
        int n = nums.size();
        for (int i = 0; i + 1 < n; i++) {
            int left = nums[i];
            int right = nums[i + 1];
            if (left <= right) {
                continue;
            }
            if (changed) {
                return false;
            }
            changed = true;
            // At an end of the list there is no neighbour, so nothing blocks that change.
            int before = i > 0 ? nums[i - 1] : right;
            int after = i + 2 < n ? nums[i + 2] : left;
            bool canLower = before <= right;
            bool canRaise = after >= left;
            if (!canLower && !canRaise) {
                return false;
            }
        }
        return true;
    }
};
