#include <vector>
using namespace std;

class Solution {
public:
    bool canPartition(vector<int>& nums) {
        int total = 0;
        for (int x : nums) total += x;
        if (total % 2 != 0) return false;
        return pick(nums, total / 2, 0, 0);
    }

private:
    bool pick(const vector<int>& nums, int half, int i, int soFar) {
        if (soFar == half) return true;
        if (soFar > half || i == (int)nums.size()) return false;
        // Put this number in the group, then try leaving it out (adding 0).
        for (int added : {nums[i], 0}) {
            if (pick(nums, half, i + 1, soFar + added)) return true;
        }
        return false;
    }
};
