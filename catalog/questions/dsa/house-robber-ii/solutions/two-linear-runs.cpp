#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rob(vector<int>& nums) {
        if (nums.size() == 1) {
            return nums[0];
        }
        vector<int> withoutFirst(nums.begin() + 1, nums.end());
        vector<int> withoutLast(nums.begin(), nums.end() - 1);
        return max(lineMax(withoutFirst), lineMax(withoutLast));
    }

private:
    int lineMax(const vector<int>& houses) {
        int take = 0;
        int skip = 0;
        for (int money : houses) {
            int nextTake = skip + money;
            skip = max(skip, take);
            take = nextTake;
        }
        return max(take, skip);
    }
};
