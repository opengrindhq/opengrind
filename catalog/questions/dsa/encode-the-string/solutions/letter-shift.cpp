#include <string>
using namespace std;

class Solution {
public:
    string encodeString(string s) {
        for (char& ch : s) {
            int pos = ch - 'a';
            bool vowel = ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u';
            pos = vowel ? (pos + 1) % 26 : (pos + 25) % 26;
            ch = 'a' + pos;
        }
        return s;
    }
};
