#include <string>
using namespace std;

class Solution {
public:
    int minOperations(string s) {
        string x = s;  // 500 digits don't fit in a built-in integer, so x stays a string of digits
        int steps = 0;
        while (x.find('1') != string::npos) {  // a 1 is left, so x is not 0
            char lastDigit = x.back();
            if (lastDigit == '1') {
                x.back() = '0';  // subtract 1
            } else {
                x.pop_back();  // halve
            }
            steps++;
        }
        return steps;
    }
};
