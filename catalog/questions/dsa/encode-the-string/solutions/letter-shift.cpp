#include <string>
using namespace std;

class Solution {
public:
    string encodeString(string s) {
        for (char& ch : s) {
            int place = ch - 'a';
            bool vowel = ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u';
            int moved = vowel ? (place + 1) % 26 : (place + 25) % 26;
            ch = 'a' + moved;
        }
        return s;
    }
};
