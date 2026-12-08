#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minBitwiseArray(vector<int>& nums) {
        vector<int> ans;
        for (int p : nums) {
            // t is the lowest bit of p that is off. The answer clears the bit just below it.
            int t = 0;
            while ((p >> t) & 1) t++;
            ans.push_back(t == 0 ? -1 : p ^ (1 << (t - 1)));
        }
        return ans;
    }
};
