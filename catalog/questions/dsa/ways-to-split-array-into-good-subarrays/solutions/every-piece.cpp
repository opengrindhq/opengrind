#include <vector>
using namespace std;

class Solution {
public:
    int numberOfGoodSubarraySplits(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        pieces.clear();
        ways = 0;
        cutFrom(nums, 0);
        return (int)(ways % MOD);
    }

private:
    vector<vector<int>> pieces;
    long long ways = 0;

    void cutFrom(const vector<int>& nums, int start) {
        if (start == (int)nums.size()) {
            ways++;
            return;
        }
        int ones = 0;
        for (int end = start; end < (int)nums.size(); end++) {
            ones += nums[end];
            if (ones == 2) break;
            if (ones == 1) {
                // This piece holds one 1, so it may end here. Then cut the rest in every way.
                pieces.push_back(vector<int>(nums.begin() + start, nums.begin() + end + 1));
                cutFrom(nums, end + 1);
                pieces.pop_back();
            }
        }
    }
};
