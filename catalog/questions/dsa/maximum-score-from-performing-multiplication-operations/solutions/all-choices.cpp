#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumScore(vector<int>& nums, vector<int>& multipliers) {
        return best(nums, multipliers, 0, 0, (int)nums.size() - 1);
    }

private:
    // The most that turns t, t + 1, ... can add when nums[lo..hi] is what is left.
    int best(const vector<int>& nums, const vector<int>& multipliers, int t, int lo, int hi) {
        if (t == (int)multipliers.size()) return 0;
        int frontGain = multipliers[t] * nums[lo];
        int frontRest = best(nums, multipliers, t + 1, lo + 1, hi);
        int frontTotal = frontGain + frontRest;
        int backGain = multipliers[t] * nums[hi];
        int backRest = best(nums, multipliers, t + 1, lo, hi - 1);
        int backTotal = backGain + backRest;
        int total = max(frontTotal, backTotal);
        return total;
    }
};
