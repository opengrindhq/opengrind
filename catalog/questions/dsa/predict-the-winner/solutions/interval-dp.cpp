#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool predictTheWinner(vector<int>& nums) {
        int n = nums.size();
        // best[left] is how far ahead the player to move can finish on nums[left..left + length - 1].
        vector<long long> best(nums.begin(), nums.end());
        for (int length = 2; length <= n; length++) {
            for (int left = 0; left + length <= n; left++) {
                int right = left + length - 1;
                // Both reads are stretches one number shorter, where the other player moves first.
                long long afterLeft = best[left + 1];
                long long afterRight = best[left];
                long long takeLeft = nums[left] - afterLeft;
                long long takeRight = nums[right] - afterRight;
                best[left] = max(takeLeft, takeRight);
            }
        }
        return best[0] >= 0;
    }
};
