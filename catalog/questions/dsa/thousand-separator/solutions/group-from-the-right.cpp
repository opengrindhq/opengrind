#include <string>
using namespace std;

class Solution {
public:
    string thousandSeparator(int n) {
        string s = to_string(n);
        string out;
        int len = (int)s.size();
        for (int i = 0; i < len; i++) {
            // A dot goes before a digit when the digits from there to the end are a multiple of three, except at the front.
            if (i > 0 && (len - i) % 3 == 0) {
                out += '.';
            }
            out += s[i];
        }
        return out;
    }
};
