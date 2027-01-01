#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    int numberOfSpecialChars(string word) {
        string special;
        for (char c : word) {
            char capital = (char)toupper((unsigned char)c);
            // Start only from a lowercase letter that isn't counted yet.
            if (c == capital || special.find(c) != string::npos) continue;
            for (char other : word) {
                if (other == capital) {
                    special += c;
                    break;
                }
            }
        }
        return (int)special.size();
    }
};
