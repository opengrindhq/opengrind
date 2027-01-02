#include <string>
using namespace std;

class Solution {
public:
    int evaluateBinaryExpression(string s) {
        while (s.size() >= 3) {
            int left = s[0] - '0';
            char op = s[1];
            int bit = s[2] - '0';
            int value;
            if (op == 'A') value = left & bit;
            else if (op == 'B') value = left | bit;
            else value = left ^ bit;
            string rest = s.substr(3);
            s = char('0' + value) + rest;
        }
        return s[0] - '0';
    }
};
