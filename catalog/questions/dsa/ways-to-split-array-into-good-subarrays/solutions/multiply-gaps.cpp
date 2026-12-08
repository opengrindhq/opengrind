#include <vector>
using namespace std;

class Solution {
public:
    int numberOfGoodSubarraySplits(vector<int>& nums) {
        const long long MOD = 1000000007LL;
        long long answer = 0;
        int lastOne = -1;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] == 1) {
                answer = lastOne == -1 ? 1 : answer * (i - lastOne) % MOD;
                lastOne = i;
            }
        }
        return (int)answer;
    }
};
