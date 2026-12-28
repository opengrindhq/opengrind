#include <string>
using namespace std;

class Solution {
public:
    bool doesAliceWin(string s) {
        for (char letter : s) {
            if (string("aeiou").find(letter) != string::npos) return true;
        }
        return false;
    }
};
