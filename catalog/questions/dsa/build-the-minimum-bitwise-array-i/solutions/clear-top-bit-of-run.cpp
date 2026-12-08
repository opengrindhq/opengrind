#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minBitwiseArray(vector<int>& nums) {
        vector<int> ans;
        for (int p : nums) {
            if (p % 2 == 0) {
                ans.push_back(-1);
                continue;
            }
            // The first zero bit of p sits just above its run of ones at the end.
            int bit = 1;
            while (p & bit) {
                bit <<= 1;
            }
            ans.push_back(p - (bit >> 1));
        }
        return ans;
    }
};
