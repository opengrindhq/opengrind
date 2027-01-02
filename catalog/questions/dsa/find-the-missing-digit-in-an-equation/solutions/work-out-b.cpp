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
        int b = a / c;
        string bDigits = to_string(b);
        for (size_t place = 0; place < bText.size(); place++) {
            if (bText[place] == 'x') return bDigits[place] - '0';
        }
        return -1;
    }
};
