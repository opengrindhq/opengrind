#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxSumNoThree(vector<int>& nums) {
        const long long NEG = -1000000000000000000LL;
        long long skip = 0, one = NEG, two = NEG;
        for (int x : nums) {
            long long nskip = max({skip, one, two});
            long long none = skip + x;
            long long ntwo = one + x;
            skip = nskip;
            one = none;
            two = ntwo;
        }
        return (int)max({skip, one, two});
    }
};
