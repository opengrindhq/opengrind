#include <string>
using namespace std;

class Solution {
public:
    int calculate(string s) {
        s += '+';
        int total = 0, term = 0, number = 0;
        char op = '+';
        for (char ch : s) {
            if (ch == ' ') continue;
            if (ch >= '0' && ch <= '9') {
                number = number * 10 + (ch - '0');
                continue;
            }
            if (op == '+') {
                total += term;
                term = number;
            } else if (op == '-') {
                total += term;
                term = -number;
            } else if (op == '*') {
                term *= number;
            } else {
                term /= number;  // C++ integer division truncates toward zero
            }
            op = ch;
            number = 0;
        }
        return total + term;
    }
};
