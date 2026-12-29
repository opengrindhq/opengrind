#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxAlternatingSum(vector<int>& nums) {
        return choose(nums, -1, 1, 0);
    }

private:
    // The best score reachable from this choice, whose last pick was nums[last] (-1 for no picks).
    long long choose(const vector<int>& nums, int last, int sign, long long score) {
        long long best = score;  // stop here, with no more picks
        for (int i = last + 1; i < (int)nums.size(); i++) {
            int picked = sign * nums[i];  // added when sign is 1, taken away when it is -1
            best = max(best, choose(nums, i, -sign, score + picked));
        }
        return best;
    }
};
