#include <string>
using namespace std;

class Solution {
public:
    string toLowerCase(string s) {
        for (char& ch : s) {
            if (ch >= 'A' && ch <= 'Z') {
                // 'a' is 32 above 'A' in character codes.
                ch = (char)(ch + 32);
            }
        }
        return s;
    }
};
