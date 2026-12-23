#include <vector>
using namespace std;

class Solution {
public:
    vector<int> singleNumber(vector<int>& nums) {
        int total = 0;
        for (int value : nums) {
            total ^= value; // a pair cancels itself out
        }
        // The lowest place where the two singles differ. Negating as unsigned can't overflow, even for the smallest int.
        unsigned int bits = (unsigned int)total;
        unsigned int low = bits & (0u - bits);
        int first = 0;
        for (int value : nums) {
            if (((unsigned int)value & low) != 0) {
                first ^= value; // only the group that has the bit
            }
        }
        int second = total ^ first;
        return {first, second};
    }
};
