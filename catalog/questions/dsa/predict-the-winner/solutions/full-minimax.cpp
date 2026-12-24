#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool predictTheWinner(vector<int>& nums) {
        return lead(nums, 0, (int)nums.size() - 1) >= 0;
    }

private:
    // How far ahead the player to move can finish on nums[left..right], trying every line of play.
    int lead(const vector<int>& nums, int left, int right) {
        if (left == right) return nums[left];
        int afterLeft = lead(nums, left + 1, right); // the other player's lead once the left end is gone
        int takeLeft = nums[left] - afterLeft;
        int afterRight = lead(nums, left, right - 1);
        int takeRight = nums[right] - afterRight;
        int best = max(takeLeft, takeRight);
        return best;
    }
};
