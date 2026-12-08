#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int rob(vector<int>& nums) {
        int taken = 0, skipped = 0;
        for (int money : nums) {
            int nextSkipped = max(taken, skipped);
            taken = skipped + money;
            skipped = nextSkipped;
        }
        return max(taken, skipped);
    }
};
