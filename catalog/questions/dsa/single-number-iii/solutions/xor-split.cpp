#include <vector>
using namespace std;

class Solution {
public:
    vector<int> singleNumber(vector<int>& nums) {
        int total = 0;
        for (int x : nums) total ^= x;
        // Unsigned negation avoids overflow when total is the smallest int.
        unsigned int t = (unsigned int)total;
        unsigned int low = t & (0u - t);
        int first = 0;
        for (int x : nums) {
            if (((unsigned int)x & low) != 0) first ^= x;
        }
        return {first, total ^ first};
    }
};
