#include <vector>
using namespace std;

class Solution {
public:
    int countPartitions(vector<int>& nums) {
        int total = 0;
        for (int num : nums) total += num;
        int left = 0;
        int count = 0;
        // The last position is not a cut: nothing would be left on the right.
        for (int i = 0; i < (int)nums.size() - 1; i++) {
            int moved = nums[i]; // the one number that crosses to the left part
            left += moved;
            int right = total - left;
            int difference = left - right;
            if (difference % 2 == 0) count++;
        }
        return count;
    }
};
