#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    int missingDigit(string equation) {
        for (char &ch : equation) {
            if (ch == '/' || ch == '=') ch = ' ';
        }
        istringstream in(equation);
        string a, b, c;
        in >> a >> b >> c;
        for (int digit = 0; digit <= 9; digit++) {
            string filled = b;
            for (char &ch : filled) {
                if (ch == 'x') ch = (char)('0' + digit);
            }
            if (filled[0] == '0') continue;
            if (stoi(a) == stoi(filled) * stoi(c)) return digit;
        }
        return -1;
    }
};
