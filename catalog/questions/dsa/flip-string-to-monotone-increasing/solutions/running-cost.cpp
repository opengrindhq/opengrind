#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minFlipsMonoIncr(string s) {
        int flips = 0;  // fewest flips that leave the part read so far in order
        int ones = 0;  // the 1s read so far
        for (char c : s) {
            if (c == '1') {
                ones++;  // a 1 can stay where it is at no cost
            } else {
                int flipThis = flips + 1;  // this 0 becomes a 1, on top of the best so far
                int keepThis = ones;  // this 0 stays, so every earlier 1 becomes a 0
                flips = min(flipThis, keepThis);
            }
        }
        return flips;
    }
};
