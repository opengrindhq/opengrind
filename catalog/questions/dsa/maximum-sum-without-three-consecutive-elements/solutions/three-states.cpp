#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumNoThree(vector<int>& nums) {
        const long long NEG = -1000000000000000000LL;
        // The best sum for each run at the end: no run, a run of one, a run of two.
        long long skip = 0, one = NEG, two = NEG;
        for (int x : nums) {
            long long newSkip = max({skip, one, two});
            long long newOne = skip + x;
            long long newTwo = one + x;
            skip = newSkip;
            one = newOne;
            two = newTwo;
        }
        return (int)max({skip, one, two});
    }
};
