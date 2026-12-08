#include <string>
using namespace std;

class Solution {
public:
    string freqAlphabets(string s) {
        string out;
        size_t i = 0;
        while (i < s.size()) {
            if (i + 2 < s.size() && s[i + 2] == '#') {
                int code = (s[i] - '0') * 10 + (s[i + 1] - '0');
                out += char('a' + code - 1);
                i += 3;
            } else {
                out += char('a' + (s[i] - '1'));
                i += 1;
            }
        }
        return out;
    }
};
