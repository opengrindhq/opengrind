#include <vector>
using namespace std;

class Solution {
public:
    bool check(vector<int>& nums) {
        int n = (int)nums.size();
        int drops = 0;
        for (int i = 0; i < n; i++) {
            // The last pair wraps around to the first value, because a shift moves the join there.
            if (nums[i] > nums[(i + 1) % n]) {
                drops++;
            }
        }
        return drops <= 1;
    }
};
