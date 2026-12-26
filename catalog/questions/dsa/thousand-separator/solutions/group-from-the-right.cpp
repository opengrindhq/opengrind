#include <string>
using namespace std;

class Solution {
public:
    string thousandSeparator(int n) {
        string s = to_string(n);
        string out;
        int len = (int)s.size();
        for (int i = 0; i < len; i++) {
            int remaining = len - i;  // the digits from this one to the end
            int over = remaining % 3;  // what is left when groups of three are taken from the end
            // After the first digit, a group starts here when none are over. The first digit needs no dot in front.
            if (i > 0 && over == 0) {
                out += '.';
            }
            out += s[i];
        }
        return out;
    }
};
