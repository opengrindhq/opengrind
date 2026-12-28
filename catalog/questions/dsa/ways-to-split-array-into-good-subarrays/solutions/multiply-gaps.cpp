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
                if (lastOne == -1) {
                    answer = 1;
                } else {
                    // The piece holding this 1 can start at any place after the last 1.
                    int places = i - lastOne;
                    answer = answer * places % MOD;
                }
                lastOne = i;
            }
        }
        return (int)answer;
    }
};
