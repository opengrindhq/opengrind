#include <string>
using namespace std;

class Solution {
public:
    int numSteps(string s) {
        int steps = 0;
        int carry = 0;
        for (int i = (int)s.size() - 1; i > 0; i--) {
            int total = (s[i] - '0') + carry;
            if (total == 0) {
                steps += 1;
            } else if (total == 1) {
                steps += 2;
                carry = 1;
            } else {
                steps += 1;
                carry = 1;
            }
        }
        return steps + carry;
    }
};
