#include <string>
using namespace std;

class Solution {
public:
    int numSteps(string s) {
        string x = s;  // 500 digits don't fit in a built-in integer, so x stays a string of digits
        int steps = 0;
        while (x != "1") {
            if (x.back() == '0') {
                x.pop_back();  // halve
            } else {
                // Add 1: the ones at the end turn to 0, and the next digit takes the 1.
                int i = (int)x.size() - 1;
                while (i >= 0 && x[i] == '1') {
                    x[i] = '0';
                    i--;
                }
                if (i >= 0) {
                    x[i] = '1';
                } else {
                    x.insert(x.begin(), '1');
                }
            }
            steps += 1;
        }
        return steps;
    }
};
