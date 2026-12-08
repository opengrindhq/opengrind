#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int adds = 0, longest = 0;
        for (int x : nums) {
            int ones = 0, bits = 0;
            for (int t = x; t > 0; t >>= 1) {
                ones += t & 1;
                bits++;
            }
            adds += ones;
            longest = max(longest, bits);
        }
        return adds + max(longest - 1, 0);
    }
};
