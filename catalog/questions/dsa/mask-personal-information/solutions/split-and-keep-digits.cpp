#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string maskPersonalInfo(string s) {
        if (s.find('@') != string::npos) {
            for (char &c : s) c = tolower(c);  // lowercase first, so the domain changes too
            size_t at = s.find('@');
            string name = s.substr(0, at);
            string domain = s.substr(at + 1);
            return name.substr(0, 1) + "*****" + name.substr(name.size() - 1) + "@" + domain;
        }
        string digits;
        for (char c : s)
            if (isdigit(c)) digits += c;
        int codeLength = (int)digits.size() - 10;  // the digits in front of the local number
        string prefix;
        if (codeLength > 0) prefix = "+" + string(codeLength, '*') + "-";
        return prefix + "***-***-" + digits.substr(digits.size() - 4);
    }
};
