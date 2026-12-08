#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool predictTheWinner(vector<int>& nums) {
        int n = nums.size();
        // best[left] is the most the player to move can get ahead on nums[left..left + length - 1].
        vector<long long> best(nums.begin(), nums.end());
        for (int length = 2; length <= n; length++) {
            for (int left = 0; left + length <= n; left++) {
                int right = left + length - 1;
                // Take an end; the opponent then plays on the rest, so subtract their best lead there.
                best[left] = max(nums[left] - best[left + 1], nums[right] - best[left]);
            }
        }
        return best[0] >= 0;
    }
};
