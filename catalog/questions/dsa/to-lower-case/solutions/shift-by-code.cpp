#include <string>
using namespace std;

class Solution {
public:
    string toLowerCase(string s) {
        string out;
        for (char ch : s) {
            int code = ch;
            // 65 is the code of 'A' and 90 the code of 'Z'. Both ends count.
            if (code >= 65 && code <= 90) {
                // Every small letter's code is 32 more than its capital's.
                int small = code + 32;
                out += (char)small;
            } else {
                out += ch;
            }
        }
        return out;
    }
};
