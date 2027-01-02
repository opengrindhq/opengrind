#include <sstream>
#include <string>
using namespace std;

class Solution {
public:
    int missingDigit(string equation) {
        istringstream in(equation);
        int a, c;
        string bText;
        char divide, equals;
        in >> a >> divide >> bText >> equals >> c;
        size_t place = bText.find('x');
        for (int digit = 0; digit <= 9; digit++) {
            string filled = bText;
            filled[place] = (char)('0' + digit);
            if (filled[0] == '0') continue;
            int product = stoi(filled) * c;
            if (product == a) return digit;
        }
        return -1;
    }
};
