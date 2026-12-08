#include <cctype>
#include <string>
using namespace std;

class Solution {
public:
    string maskPersonalInfo(string s) {
        if (s.find('@') != string::npos) {
            for (char &c : s) c = tolower(c);
            size_t at = s.find('@');
            string name = s.substr(0, at);
            string domain = s.substr(at + 1);
            return name.substr(0, 1) + "*****" + name.substr(name.size() - 1) + "@" + domain;
        }
        string digits;
        for (char c : s)
            if (isdigit(c)) digits += c;
        string prefix;
        if (digits.size() > 10) prefix = "+" + string(digits.size() - 10, '*') + "-";
        return prefix + "***-***-" + digits.substr(digits.size() - 4);
    }
};
