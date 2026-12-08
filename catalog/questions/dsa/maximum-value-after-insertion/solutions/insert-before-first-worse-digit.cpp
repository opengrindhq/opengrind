#include <string>
using namespace std;

class Solution {
public:
    string maxValue(string n, int x) {
        char digit = (char)('0' + x);
        if (n[0] == '-') {
            // A negative number is largest when its size is smallest.
            for (size_t i = 1; i < n.size(); i++) {
                if (n[i] > digit) return n.substr(0, i) + digit + n.substr(i);
            }
        } else {
            for (size_t i = 0; i < n.size(); i++) {
                if (n[i] < digit) return n.substr(0, i) + digit + n.substr(i);
            }
        }
        return n + digit;
    }
};
