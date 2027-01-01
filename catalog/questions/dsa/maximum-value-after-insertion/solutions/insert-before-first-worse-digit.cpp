#include <string>
using namespace std;

class Solution {
public:
    string maxValue(string n, int x) {
        char digit = (char)('0' + x);
        bool negative = n[0] == '-';
        size_t start = negative ? 1 : 0;
        for (size_t i = start; i < n.size(); i++) {
            // A negative number is largest when its size is smallest, so there a bigger digit is the worse one.
            bool worse = negative ? n[i] > digit : n[i] < digit;
            if (worse) {
                return n.substr(0, i) + digit + n.substr(i);
            }
        }
        return n + digit;
    }
};
