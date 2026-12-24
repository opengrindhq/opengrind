#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string licenseKeyFormatting(string s, int k) {
        string key;
        for (char c : s) {
            if (c != '-') key += static_cast<char>(toupper(static_cast<unsigned char>(c)));
        }
        int pos = static_cast<int>(key.size()) - k;
        while (pos > 0) {
            key = key.substr(0, pos) + "-" + key.substr(pos);  // a new string: every character is copied
            pos -= k;
        }
        return key;
    }
};
