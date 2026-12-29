#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        int ops = 0;
        int flipped = 0;  // 1 when an odd number of flips reach the value we are at
        for (int x : nums) {
            int value = x ^ flipped;  // what this value reads after the flips so far
            if (value == 0) {  // only a flip starting here can mend it
                ops++;
                flipped ^= 1;
            }
        }
        return ops;
    }
};
